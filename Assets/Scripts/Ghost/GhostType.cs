namespace BhootScope.Ghost
{
    /// <summary>
    /// Defines the different types of ghosts with unique behaviors and detection patterns.
    /// </summary>
    public enum GhostType
    {
        /// <summary>
        /// Aggressive ghost that actively hunts players. High EMF readings, no orbs.
        /// </summary>
        Poltergeist,

        /// <summary>
        /// Shy ghost that avoids players but leaves strong evidence. Spirit orbs visible.
        /// </summary>
        Spirit,

        /// <summary>
        /// Cold ghost with freezing temperatures. Visible breath, ice formation.
        /// </summary>
        Wraith,

        /// <summary>
        /// Violent ghost with sudden aggression. EMF spikes, thrown objects.
        /// </summary>
        Demon,

        /// <summary>
        /// Child ghost with playful behavior. Music box sounds, toys moving.
        /// </summary>
        Banshee,

        /// <summary>
        /// Shadow entity with limited visibility. Moves through walls.
        /// </summary>
        Shade,

        /// <summary>
        /// Territorial ghost defending specific room. Zone-based behavior.
        /// </summary>
        Yurei,

        /// <summary>
        /// Intelligent ghost that learns player patterns. Adaptive behavior.
        /// </summary>
        Oni
    }

    /// <summary>
    /// Configuration data for each ghost type.
    /// </summary>
    [System.Serializable]
    public class GhostTypeData
    {
        public GhostType Type;
        public string DisplayName;
        public float AggressionLevel; // 0-1
        public float MovementSpeed; // m/s
        public float DetectionRange; // meters
        public bool CanPassThroughWalls;
        public bool EmitsEMF;
        public bool ShowsOrbs;
        public bool CausesTemperatureDrop;
        public bool CanThrowObjects;
        public bool RespondsToSpiritBox;
        public float HuntingThreshold; // Sanity level to trigger hunting
        public string Description;

        /// <summary>
        /// Gets default configuration for a specific ghost type.
        /// </summary>
        public static GhostTypeData GetDefaultData(GhostType type)
        {
            switch (type)
            {
                case GhostType.Poltergeist:
                    return new GhostTypeData
                    {
                        Type = GhostType.Poltergeist,
                        DisplayName = "Poltergeist",
                        AggressionLevel = 0.8f,
                        MovementSpeed = 2.5f,
                        DetectionRange = 15f,
                        CanPassThroughWalls = false,
                        EmitsEMF = true,
                        ShowsOrbs = false,
                        CausesTemperatureDrop = false,
                        CanThrowObjects = true,
                        RespondsToSpiritBox = true,
                        HuntingThreshold = 0.5f,
                        Description = "Aggressive ghost known for throwing objects and causing chaos."
                    };

                case GhostType.Spirit:
                    return new GhostTypeData
                    {
                        Type = GhostType.Spirit,
                        DisplayName = "Spirit",
                        AggressionLevel = 0.4f,
                        MovementSpeed = 1.5f,
                        DetectionRange = 10f,
                        CanPassThroughWalls = false,
                        EmitsEMF = true,
                        ShowsOrbs = true,
                        CausesTemperatureDrop = false,
                        CanThrowObjects = false,
                        RespondsToSpiritBox = true,
                        HuntingThreshold = 0.3f,
                        Description = "Common ghost that is relatively calm but leaves strong evidence."
                    };

                case GhostType.Wraith:
                    return new GhostTypeData
                    {
                        Type = GhostType.Wraith,
                        DisplayName = "Wraith",
                        AggressionLevel = 0.6f,
                        MovementSpeed = 2f,
                        DetectionRange = 12f,
                        CanPassThroughWalls = true,
                        EmitsEMF = true,
                        ShowsOrbs = false,
                        CausesTemperatureDrop = true,
                        CanThrowObjects = false,
                        RespondsToSpiritBox = false,
                        HuntingThreshold = 0.4f,
                        Description = "Freezing entity that can pass through walls and cause extreme cold."
                    };

                case GhostType.Demon:
                    return new GhostTypeData
                    {
                        Type = GhostType.Demon,
                        DisplayName = "Demon",
                        AggressionLevel = 0.95f,
                        MovementSpeed = 3f,
                        DetectionRange = 20f,
                        CanPassThroughWalls = false,
                        EmitsEMF = true,
                        ShowsOrbs = false,
                        CausesTemperatureDrop = false,
                        CanThrowObjects = true,
                        RespondsToSpiritBox = true,
                        HuntingThreshold = 0.7f,
                        Description = "Extremely dangerous entity with high aggression and frequent hunts."
                    };

                case GhostType.Banshee:
                    return new GhostTypeData
                    {
                        Type = GhostType.Banshee,
                        DisplayName = "Banshee",
                        AggressionLevel = 0.5f,
                        MovementSpeed = 1.8f,
                        DetectionRange = 8f,
                        CanPassThroughWalls = false,
                        EmitsEMF = true,
                        ShowsOrbs = true,
                        CausesTemperatureDrop = false,
                        CanThrowObjects = true,
                        RespondsToSpiritBox = true,
                        HuntingThreshold = 0.4f,
                        Description = "Child-like ghost with playful behavior, attracted to music and toys."
                    };

                case GhostType.Shade:
                    return new GhostTypeData
                    {
                        Type = GhostType.Shade,
                        DisplayName = "Shade",
                        AggressionLevel = 0.3f,
                        MovementSpeed = 1.2f,
                        DetectionRange = 6f,
                        CanPassThroughWalls = true,
                        EmitsEMF = false,
                        ShowsOrbs = true,
                        CausesTemperatureDrop = true,
                        CanThrowObjects = false,
                        RespondsToSpiritBox = false,
                        HuntingThreshold = 0.2f,
                        Description = "Shy shadow entity that avoids direct contact with players."
                    };

                case GhostType.Yurei:
                    return new GhostTypeData
                    {
                        Type = GhostType.Yurei,
                        DisplayName = "Yurei",
                        AggressionLevel = 0.7f,
                        MovementSpeed = 2.2f,
                        DetectionRange = 10f,
                        CanPassThroughWalls = false,
                        EmitsEMF = true,
                        ShowsOrbs = true,
                        CausesTemperatureDrop = true,
                        CanThrowObjects = true,
                        RespondsToSpiritBox = true,
                        HuntingThreshold = 0.5f,
                        Description = "Territorial ghost that strongly defends its domain."
                    };

                case GhostType.Oni:
                    return new GhostTypeData
                    {
                        Type = GhostType.Oni,
                        DisplayName = "Oni",
                        AggressionLevel = 0.85f,
                        MovementSpeed = 2.8f,
                        DetectionRange = 18f,
                        CanPassThroughWalls = false,
                        EmitsEMF = true,
                        ShowsOrbs = false,
                        CausesTemperatureDrop = false,
                        CanThrowObjects = true,
                        RespondsToSpiritBox = true,
                        HuntingThreshold = 0.6f,
                        Description = "Intelligent entity that adapts to player behavior patterns."
                    };

                default:
                    return GetDefaultData(GhostType.Spirit);
            }
        }
    }
}
