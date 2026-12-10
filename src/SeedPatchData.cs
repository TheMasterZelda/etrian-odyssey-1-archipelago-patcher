namespace etrian_odyssey_ap_patcher
{
    /// <summary>
    /// Contains all the seed specific data to patch.
    /// </summary>
    public class SeedPatchData
    {
        public string Version { get; set; }
        public string Seed { get; set; }
        public int Slot { get; set; }
        public string Name { get; set; }
        public string GoalString { get; set; }
        public bool? MinimizeQuestMaterialGrind { get; set; }
        public int? ShopUnlockMaterialCostDivider { get; set; }
        public int? MaterialSellValueMultiplier { get; set; }
        public bool? RadhaNoteIsShuffed { get; set; }
        public bool? ShortcutsEnabled { get; set; }
        public bool? BidirectionalShortcutsEnabled { get; set; }
        public bool? RemoveMissionsBacktracking { get; set; }
        public SeedPatchInitialValues InitialValues { get; set; }
        public List<SeedPatchTreasureData> TreasureBoxes { get; set; }
        public List<SeedPatchQuestHintData> QuestHints { get; set; }
        public SeedPatchRandomizedGameData RandomizedGameData { get; set; }
    }
}
