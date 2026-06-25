using VolunteerPortal.Shared;

namespace VolunteerPortal.Server.Services
{
    public class RiskScoreService
    {
        public int CalculateRiskScore(
        LoginContext current,
        LoginContext? lastKnown = null)
        {
            int score = 0;

            // Device risk
            if (lastKnown != null &&
                !string.Equals(current.Device, lastKnown.Device, StringComparison.OrdinalIgnoreCase))
            {
                score += 40;
            }

            // Location risk
            if (lastKnown != null)
            {
                var distanceKm = HaversineDistance(
                    current.Latitude,
                    current.Longitude,
                    lastKnown.Latitude,
                    lastKnown.Longitude);

                if (distanceKm > 500)
                    score += 25;

                if (distanceKm > 2000)
                    score += 40;
            }

            // Time-based risk
            var hour = current.LoginDateTime.Hour;

            // Unusual hours (e.g. 11pm - 5am)
            if (hour >= 23 || hour <= 5)
            {
                score += 20;
            }

            return Math.Min(score, 100);
        }

        // Haversine formula (distance in km)
        private double HaversineDistance(
            double lat1, double lon1,
            double lat2, double lon2)
        {
            const double R = 6371; // Earth radius (km)

            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) *
                Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) *
                Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        private double ToRadians(double deg)
            => deg * Math.PI / 180;
    }
}
