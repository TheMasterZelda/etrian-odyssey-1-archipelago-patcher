using etrian_odyssey_ap_patcher.EtrianOdyssey;
using etrian_odyssey_ap_patcher.EtrianOdyssey.Files;
using etrian_odyssey_ap_patcher.EtrianOdyssey.Table;
using etrian_odyssey_ap_patcher.NitroRom;

namespace etrian_odyssey_ap_patcher
{
    public class EtrianOdysseyFiles
    {
        private class RomFile<T> where T : BaseFile
        {
            public RomFile(FileEntry entry, T file) { file_entry = entry; base_file = file; }

            public FileEntry file_entry;
            public T base_file;
        }

        private const string DATA_DUNGEON = "/Data/Dungeon/";
        private const string DATA_PARAM = "/Data/Param/";
        private const string DATA_EVENT = "/Data/Event/";
        private Rom rom;

        private readonly RomFile<TableFile> facility_text;
        private readonly RomFile<MapDataFile>[] map_data_files;

        private readonly RomFile<TableFile> level_up;

        private readonly RomFile<TableFile> item;
        private readonly RomFile<TableFile> item_info;
        private readonly RomFile<TableFile> item_name;
        private readonly RomFile<TableFile> item_ill_info;
        private readonly RomFile<TableFile> item_compound;

        private readonly RomFile<TableFile> encount_data;
        private readonly RomFile<TableFile> enemy_data;
        private readonly RomFile<TableFile> enemy_name;

        private readonly RomFile<TableFile> dungeon_mess;

        private readonly RomFile<TableFile> government_mission_data;
        private readonly RomFile<TableFile> government_mission_name;

        private readonly RomFile<TableFile> player_skill;
        private readonly RomFile<TableFile> player_skill_name;
        private readonly RomFile<TableFile> camp_skill_info;
        private readonly RomFile<TableFile> camp_skill_exe_info;
        private readonly RomFile<TableFile> camp_skill_custom_next_mes;

        private readonly RomFile<TableFile> skill_2_effect;
        private readonly RomFile<TableFile> battle_skill_info;

        private readonly RomFile<TableFile> class_2_skill;

        private readonly RomFile<TableFile> skill_item_cut_data;
        private readonly RomFile<TableFile> skill_item_mining_data;
        private readonly RomFile<TableFile> skill_item_pick_data;

        private readonly RomFile<TableFile> bar_quest_data;
        private readonly RomFile<TableFile> bar_quest_name;
        private readonly RomFile<TableFile> bar_quest_mess;

        private readonly RomFile<TableFile> fenemy;

        private readonly RomFile<TableFile> event_index;

        private readonly RomFile<EventFile>[] dungeon_event_files;

        private RomFile<EventFile> event_shop;
        private RomFile<EventFile> event_mis_000;
        private RomFile<EventFile> event_mis_001;
        private RomFile<EventFile> event_mis_002;

        public EventFile EventDun07f => dungeon_event_files[6].base_file;
        public EventFile EventDun13f => dungeon_event_files[12].base_file;
        public EventFile EventShop => event_shop.base_file;
        public EventFile EventMission0 => event_mis_000.base_file;
        public EventFile EventMission1 => event_mis_001.base_file;
        public EventFile EventMission2 => event_mis_002.base_file;

        public EtrianOdysseyFiles(Rom rom)
        {
            this.rom = rom;


            ////var event_dungeon_gimmic = LoadArchiveFile(DATA_EVENT + "EventDungeonGimmic.bin");

            ////var event_index = LoadTableFile(DATA_PARAM + "EventIndex.tbb");
            ////var event_message = LoadArchiveFile(DATA_EVENT + "EventMessage.bin");
            //var event_message_dungeon_gimmic = LoadArchiveFile(DATA_EVENT + "EventMessageDungeonGimmic.bin");


            //for (int f = 0; f < event_message_dungeon_gimmic.base_file.Blocks.Length; f++)
            //{
            //    BaseFile file = event_message_dungeon_gimmic.base_file.Blocks[f];
            //    if (file is TableFile)
            //    {
            //        for (int r = 0; r < ((TableFile)file).Tables.Length; r++)
            //        {
            //            BaseTable table = ((TableFile)file).Tables[r];
            //            if (table is MessageTable)
            //            {
            //                MessageTable mtable = ((MessageTable)table);

            //                for (int i = 0; i < mtable.Messages.Length; i++)
            //                {
            //                   // EtrianString str = mtable.Messages[i];
            //                   // if (str.StringValue.StartsWith("The distant howling of"))
            //                   //     throw new NotImplementedException();

            //                }

            //            }
            //        }
            //    }
            //}

            //var temp = LoadTableFile(DATA_PARAM + "MapCorrect.tbb");
            //var temp2 = LoadTableFile(DATA_PARAM + "MapDrawArea.tbb");
            fenemy = LoadTableFile(DATA_PARAM + "FEnemyData.tbb");


            level_up = LoadTableFile(DATA_PARAM + "LevelUp.tbb");

            encount_data = LoadTableFile(DATA_PARAM + "EncountData.tbb");
            item = LoadTableFile(DATA_PARAM + "Item.tbb");
            item_info = LoadTableFile(DATA_PARAM + "ItemInfo.cmp");
            item_name = LoadTableFile(DATA_PARAM + "ItemName.cmp");
            item_ill_info = LoadTableFile(DATA_PARAM + "itemIllInfo.cmp");
            item_compound = LoadTableFile(DATA_PARAM + "ItemCompound.tbb");
            facility_text = LoadTableFile(DATA_PARAM + "FacilityText.cmp");
            dungeon_mess = LoadTableFile(DATA_DUNGEON + "DungeonMess.mbb");

            encount_data = LoadTableFile(DATA_PARAM + "EncountData.tbb");
            enemy_data = LoadTableFile(DATA_PARAM + "EnemyData.tbb");
            enemy_name = LoadTableFile(DATA_PARAM + "EnemyName.mbb");

            government_mission_data = LoadTableFile(DATA_PARAM + "GovernmentMissionData.cmp");
            government_mission_name = LoadTableFile(DATA_PARAM + "GovernmentMissionName.cmp");

            bar_quest_data = LoadTableFile(DATA_PARAM + "BarQuestData.cmp");
            bar_quest_name = LoadTableFile(DATA_PARAM + "BarQuestName.cmp");
            bar_quest_mess = LoadTableFile(DATA_PARAM + "BarQuestMess.cmp");

            player_skill = LoadTableFile(DATA_PARAM + "PlayerSkill.tbb");
            player_skill_name = LoadTableFile(DATA_PARAM + "PlayerSkillName.mbb");
            camp_skill_info = LoadTableFile(DATA_PARAM + "CampSkillInfo.mbb");
            camp_skill_exe_info = LoadTableFile(DATA_PARAM + "CampSkillExeInfo.mbb");
            camp_skill_custom_next_mes = LoadTableFile(DATA_PARAM + "CampSkillCustomNextMes.mbb");

            skill_2_effect = LoadTableFile(DATA_PARAM + "skill2effect.tbb");

            battle_skill_info = LoadTableFile(DATA_PARAM + "BtlSkillInfo.mbb");

            class_2_skill = LoadTableFile(DATA_PARAM + "Class2Skill.tbb");

            skill_item_cut_data = LoadTableFile(DATA_PARAM + "SkillItemCutData.tbb");
            skill_item_mining_data = LoadTableFile(DATA_PARAM + "SkillItemMiningData.tbb");
            skill_item_pick_data = LoadTableFile(DATA_PARAM + "SkillItemPickData.tbb");

            event_index = LoadTableFile(DATA_PARAM + "EventIndex.tbb");

            quest09 = LoadEventFile(DATA_EVENT + "QUE_009.cmp");
            quest49 = LoadEventFile(DATA_EVENT + "QUE_049.cmp");
            event_shop = LoadEventFile(DATA_EVENT + "Shop.cmp");
            event_mis_000 = LoadEventFile(DATA_EVENT + "MIS_000.cmp");
            event_mis_001 = LoadEventFile(DATA_EVENT + "MIS_001.cmp");
            event_mis_002 = LoadEventFile(DATA_EVENT + "MIS_002.cmp");

            map_data_files = new RomFile<MapDataFile>[30];

            for (int i = 0; i < 30; i++)
            {
                map_data_files[i] = LoadMapDataFile($"/Data/MapDat/Ymd/MapB{(i + 1).ToString("00")}_ymd.cmp"); ;
            }

            dungeon_event_files = new RomFile<EventFile>[30];

            for (int i = 0; i < 30; i++)
            {
                dungeon_event_files[i] = LoadEventFile(DATA_EVENT + $"DUN_{(i + 1).ToString("00")}F.cmp");
            }
        }

        public void UpdateFiles()
        {
            UpdateFile(item_name);
            UpdateFile(item_info);
            UpdateFile(item);
            UpdateFile(fenemy);
            UpdateFile(facility_text);
            UpdateFile(dungeon_mess);
            UpdateFile(item_compound);
            UpdateFile(class_2_skill);
            UpdateFile(bar_quest_mess);
            UpdateFile(quest09);
            UpdateFile(quest49);
            UpdateFile(event_shop);
            UpdateFile(event_index);
            UpdateFile(event_mis_000);
            UpdateFile(event_mis_001);
            UpdateFile(event_mis_002);

            foreach (RomFile<MapDataFile> file in map_data_files)
            {
                UpdateFile(file);
            }

            foreach (RomFile<EventFile> file in dungeon_event_files)
            {
                UpdateFile(file);
            }
        }

        private void UpdateFile<T>(RomFile<T> romFile) where T : BaseFile
        {
            romFile.file_entry.file_content = romFile.base_file.GetUpdatedData();
        }

        private RomFile<TableFile> LoadTableFile(string filename)
        {
            FileEntry entry = GetFile(filename);
            TableFile file = new TableFile(entry.file_content);
            return new RomFile<TableFile>(entry, file);
        }

        private RomFile<ArchiveFile> LoadArchiveFile(string filename)
        {
            FileEntry entry = GetFile(filename);
            ArchiveFile file = new ArchiveFile(entry.file_content);
            return new RomFile<ArchiveFile>(entry, file);
        }

        private RomFile<MapDataFile> LoadMapDataFile(string filename)
        {
            FileEntry entry = GetFile(filename);
            MapDataFile file = new MapDataFile(entry.file_content);
            return new RomFile<MapDataFile>(entry, file);
        }

        public FileEntry GetFile(string filename)
        {
            return rom.files[filename];
        }

        public MapDataFile GetFloorFile(int floorNumber)
        {
            return map_data_files[floorNumber - 1].base_file;
        }

        public EventFile GetFloorEventFile(int floorNumber)
        {
            return dungeon_event_files[floorNumber - 1].base_file;
        }
        public EventFile GetFloorEventFileZero(int floorNumber)
        {
            return dungeon_event_files[floorNumber].base_file;
        }


        public TableFile LevelUp => level_up.base_file;
        public TableFile EncounterData => encount_data.base_file;
        public TableFile EnemyData => enemy_data.base_file;
        public TableFile EnemyName => enemy_name.base_file;
        public TableFile GovernmentMissionData => government_mission_data.base_file;
        public TableFile GovernmentMissionName => government_mission_name.base_file;
        public TableFile BarQuestData => bar_quest_data.base_file;
        public TableFile BarQuestName => bar_quest_name.base_file;
        public TableFile BarQuestMess => bar_quest_mess.base_file;
        public TableFile Item => item.base_file;
        public TableFile ItemInfo => item_info.base_file;
        public TableFile ItemName => item_name.base_file;
        public TableFile ItemIllInfo => item_ill_info.base_file;
        public TableFile ItemCompound => item_compound.base_file;
        public TableFile FacilityText => facility_text.base_file;
        public TableFile DungeonMess => dungeon_mess.base_file;

        public TableFile PlayerSkill => player_skill.base_file;
        public TableFile PlayerSkillName => player_skill_name.base_file;
        public TableFile CampSkillInfo => camp_skill_info.base_file;
        public TableFile CampSkillExeInfo => camp_skill_exe_info.base_file;
        public TableFile CampSkillCustomNextMes => camp_skill_custom_next_mes.base_file;

        public TableFile Skill2Effect => skill_2_effect.base_file;
        public TableFile BattleSkillInfo => battle_skill_info.base_file;

        public TableFile Class2Skill => class_2_skill.base_file;

        public TableFile SkillItemCutData => skill_item_cut_data.base_file;
        public TableFile SkillItemMiningData => skill_item_mining_data.base_file;
        public TableFile SkillItemPickData => skill_item_pick_data.base_file;

        public TableFile FEnemy => fenemy.base_file;

        public TableFile EventIndex => event_index.base_file;

        public void LoadEventFiles()
        {
            quest00 = LoadEventFile(DATA_EVENT + "QUE_000.cmp");
            quest17 = LoadEventFile(DATA_EVENT + "QUE_017.cmp");
            quest22 = LoadEventFile(DATA_EVENT + "QUE_022.cmp");
            quest25 = LoadEventFile(DATA_EVENT + "QUE_025.cmp");
            quest33 = LoadEventFile(DATA_EVENT + "QUE_033.cmp");
            quest39 = LoadEventFile(DATA_EVENT + "QUE_039.cmp");
            quest44 = LoadEventFile(DATA_EVENT + "QUE_044.cmp");
            quest61 = LoadEventFile(DATA_EVENT + "QUE_061.cmp");
            quest62 = LoadEventFile(DATA_EVENT + "QUE_062.cmp");
            quest63 = LoadEventFile(DATA_EVENT + "QUE_063.cmp");
        }

        public void UpdateEventFiles()
        {
            UpdateFile(quest00);
            UpdateFile(quest17);
            UpdateFile(quest22);
            UpdateFile(quest25);
            UpdateFile(quest33);
            UpdateFile(quest39);
            UpdateFile(quest44);
            UpdateFile(quest61);
            UpdateFile(quest62);
            UpdateFile(quest63);
        }

        private RomFile<EventFile> LoadEventFile(string filename)
        {
            FileEntry entry = GetFile(filename);
            EventFile file = new EventFile(entry.file_content);
            return new RomFile<EventFile>(entry, file);
        }

        private RomFile<EventFile> quest00;
        private RomFile<EventFile> quest17;
        private RomFile<EventFile> quest22;
        private RomFile<EventFile> quest25;
        private RomFile<EventFile> quest33;
        private RomFile<EventFile> quest39;
        private RomFile<EventFile> quest44;
        private RomFile<EventFile> quest61;
        private RomFile<EventFile> quest62;
        private RomFile<EventFile> quest63;
        private RomFile<EventFile> quest09;
        private RomFile<EventFile> quest49;

        public EventFile Quest00 => quest00.base_file;
        public EventFile Quest17 => quest17.base_file;
        public EventFile Quest22 => quest22.base_file;
        public EventFile Quest25 => quest25.base_file;
        public EventFile Quest33 => quest33.base_file;
        public EventFile Quest39 => quest39.base_file;
        public EventFile Quest44 => quest44.base_file;
        public EventFile Quest61 => quest61.base_file;
        public EventFile Quest62 => quest62.base_file;
        public EventFile Quest63 => quest63.base_file;

        public EventFile Quest09 => quest09.base_file;
        public EventFile Quest49 => quest49.base_file;
    }
}
