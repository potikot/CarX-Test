using UnityEngine;

namespace CarXTest
{
    public struct InterceptResult
    {
        public Vector3 Point;
        public Vector3 ShootDirection;
    }
    
    public static class InterceptUtils
    {
        public const float Tolerance = 1e-4f;

        public const float DefaultMinAdditionalTime = 1e-3f;
        public const float DefaultMaxAdditionalTime = 10f;
        public const int DefaultMaxIterations = 200;

        public static bool TryFindIntercept(
            Vector3 shootPosition,
            TrajectoryProjectileConfigSO projectileConfig,
            Monster monster,
            out InterceptResult result)
        {
            if (projectileConfig == null || monster == null)
            {
                result = new InterceptResult();
                return false;
            }

            if (projectileConfig.Trajectory == TrajectoryType.Linear
                && monster.Movement.Type == MovementType.Linear)
                return TryFindLinearIntercept(shootPosition, projectileConfig, monster, out result);
            
            return TryFindComplexIntercept(shootPosition, projectileConfig, monster, out result);
        }

        public static bool TryFindLinearIntercept(
            Vector3 shootPosition,
            TrajectoryProjectileConfigSO projectileConfig,
            Monster monster,
            out InterceptResult result)
        {
            result = new InterceptResult();
            var toTarget = monster.transform.position + monster.CenterOffset - shootPosition;
			
            var a = Vector3.Dot(monster.Movement.Velocity, monster.Movement.Velocity) - projectileConfig.Speed * projectileConfig.Speed;
            var b = 2 * Vector3.Dot(toTarget, monster.Movement.Velocity);
            var c = Vector3.Dot(toTarget, toTarget);

            if (!TrySolveQuadratic(a, b, c, out float t))
                return false;
            if (!monster.Movement.CalculateFuturePosition(t, out Vector3 position))
                return false;
            
            result.Point = position + monster.CenterOffset;
            result.ShootDirection = (result.Point - shootPosition).normalized;
            return true;
        }

        public static bool TryFindComplexIntercept(
            Vector3 shootPosition,
            TrajectoryProjectileConfigSO projectileConfig,
            Monster monster,
            out InterceptResult result,
            float tMin = DefaultMinAdditionalTime,
            float tMax = DefaultMaxAdditionalTime,
            int maxIterations = DefaultMaxIterations)
        {
            result = new InterceptResult();
            
            float dt = (tMax - tMin) / maxIterations;
            for (float t = tMin; t <= tMax; t += dt)
            {
                if (!monster.Movement.CalculateFuturePosition(t, out Vector3 mp))
                    return false;
                if (mp == monster.transform.position
                    || VectorUtils.SqrDistance(mp, monster.transform.position) < Tolerance * Tolerance)
                    continue;
                
                mp += monster.CenterOffset;
                Vector3 v0t = mp - shootPosition - 0.5f * t * t * projectileConfig.Gravity;
                float requiredSpeed = v0t.magnitude / t;
                if (requiredSpeed - projectileConfig.Speed < Tolerance)
                    return TryBuildResultFromTime(t, shootPosition, projectileConfig, monster, out result);
            }
            
            return false;
        }

        private static bool TryBuildResultFromTime(
            float t,
            Vector3 shootPosition,
            TrajectoryProjectileConfigSO projectileConfig,
            Monster monster,
            out InterceptResult result)
        {
            result = new InterceptResult();
            if (t <= 0f)
                return false;
            if (!monster.Movement.CalculateFuturePosition(t, out Vector3 mp))
                return false;
            
            result.Point = mp + monster.CenterOffset;
            if (projectileConfig.Trajectory == TrajectoryType.Linear
                || projectileConfig.Gravity == Vector3.zero)
            {
                result.ShootDirection = (result.Point - shootPosition).normalized;
                return true;
            }
            
            Vector3 v0 = (result.Point - shootPosition - 0.5f * t * t * projectileConfig.Gravity) / t;
            result.ShootDirection = v0.normalized;
            return true;
        }

        private static bool TrySolveQuadratic(float a, float b, float c, out float positiveRoot)
        {
            positiveRoot = 0f;
            float d = b * b - 4f * a * c;
            if (d < 0f)
                return false;

            float sqrtD = Mathf.Sqrt(d);
            float den = 2f * a;
            float t1 = (-b + sqrtD) / den;
            float t2 = (-b - sqrtD) / den;

            if (t1 > 0f && t2 > 0f)
                positiveRoot = Mathf.Min(t1, t2);
            else
                positiveRoot = Mathf.Max(t1, t2);

            return positiveRoot > 0f;
        }
    }
}