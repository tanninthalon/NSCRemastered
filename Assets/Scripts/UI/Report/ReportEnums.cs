namespace NSC.UI.Report
{
    public enum BodyDescription 
    { 
        Unknown, 
        Clothed, 
        Unclothed, 
        PartlyClothed 
    }
    
    public enum BodyPart
    {
        None,
        Head,
        LeftShoulder,
        RightShoulder,
        LeftUpperArm,
        RightUpperArm,
        LeftForearm,
        RightForearm,
        LeftHand,
        RightHand,
        Chest,
        Abdomen,
        LeftThigh,
        RightThigh,
        LeftCalf,
        RightCalf,
        LeftFoot,
        RightFoot
    }

    [System.Serializable]
    public struct MarkData
    {
        public BodyPart Part;
        public string Description;
    }
    
    public enum RigorState 
    { 
        Unknown, 
        Yes, 
        No, 
        Lysed 
    }
    
    public enum MannerOfDeath 
    { 
        Null,
        Accident, 
        Natural, 
        Suicide, 
        Unknown, 
        Homicide 
    }

    /// <summary>
    /// Identifies which field in the Case Report a specific clue updates.
    /// </summary>
    public enum ReportField
    {
        None,
        Decedent,
        Age,
        Sex,
        Race,
        DateAndTimeOfExamination,
        Weight,
        Height,
        DescriptionOfTheBody,
        Rigor,
        ProbableTimeOfDeath,
        MarkAndWound,
        CauseOfDeath,
        Comment,
        MannerOfDeath
    }

    /// <summary>
    /// Identifies which field in an Organ Examination page a specific clue updates.
    /// </summary>
    public enum OrganReportField
    {
        None,
        ExaminedOrgan,
        OrganImage,
        OrganWeight,
        OrganSize,
        Color,
        MarksAndWounds,
        Comment
    }
}
