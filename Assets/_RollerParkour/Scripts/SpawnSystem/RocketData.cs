using UnityEngine;

namespace SpawnSystem
{
    [CreateAssetMenu(fileName = "RocketData", menuName = "Entities/RocketData")]
    public class RocketData : EntityData
    {
        [SerializeField]
        float initialSpawnInterval;
        [SerializeField]
        float intervalMultiplier;
        [SerializeField]
        float minSpawnInterval;
        [SerializeField]
        int distanceIntervalForDifficultyIncrease;
        [SerializeField]
        float horizontalDistance;
        [SerializeField]
        float minSpawnHeight;
        [SerializeField]
        float maxSpawnHeight;
        [SerializeField]
        float minZOffset;
        [SerializeField]
        float maxZOffset;
        
        public float InitialSpawnInterval => initialSpawnInterval;
        public float IntervalMultiplier => intervalMultiplier;
        public float MinSpawnInterval => minSpawnInterval;
        public int DistanceIntervalForDifficultyIncrease => distanceIntervalForDifficultyIncrease;
        public float HorizontalDistance => horizontalDistance;
        public float MinSpawnHeight => minSpawnHeight;
        public float MaxSpawnHeight => maxSpawnHeight;
        public float MinZOffset => minZOffset;
        public float MaxZOffset => maxZOffset;
    }
}