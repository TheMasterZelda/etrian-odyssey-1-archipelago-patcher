using System.Text;

namespace etrian_odyssey_ap_patcher.EtrianOdyssey.Event
{
    public class EventScriptCommand
    {
        public EventScriptCommand(EventCommandId commandId, object[] parameters)
        {
            CommandId = commandId;
            Parameters = parameters;
        }

        public string GetParametersAsString(EtrianString[] item_names)
        {
            if (CommandId == EventCommandId.E_COMID_FLAGON ||
                CommandId == EventCommandId.E_COMID_FLAGOFF ||
                CommandId == EventCommandId.E_COMID_TMP_FLAG_ON ||
                CommandId == EventCommandId.E_COMID_TMP_FLAG_OFF)
                return $"0x{(ushort)Parameters[0]:X3}";

            if (CommandId == EventCommandId.E_COMID_EV_GET_ITEM ||
                CommandId == EventCommandId.E_COMID_EV_LOST_ITEM ||
                CommandId == EventCommandId.E_COMID_SET_TGT_ITEM_1 ||
                CommandId == EventCommandId.E_COMID_SET_TGT_ITEM_2 ||
                CommandId == EventCommandId.E_COMID_SET_TGT_ITEM_3 ||
                CommandId == EventCommandId.E_COMID_SET_TGT_ITEM_4 ||
                CommandId == EventCommandId.E_COMID_SET_TGT_ITEM_5)
                return $"{item_names[(ushort)Parameters[0] - 1]} (0x{(ushort)Parameters[0]:X4})";

            return string.Join('+', Parameters);
        }

        public override string ToString()
        {
            return $"{CommandId}+{Parameters.Length}";
        }

        public EventCommandId CommandId;
        public object[] Parameters;
    }

    public class CommandFlagOn : EventScriptCommand
    {
        public CommandFlagOn(ushort flag) : base(EventCommandId.E_COMID_FLAGON, [flag])
        {
        }
    }

    public class CommandChrSet : EventScriptCommand
    {
        public CommandChrSet(ushort value) : base(EventCommandId.E_COMID_CHR_SET, [value])
        {
        }
    }

    public class CommandChrIn : EventScriptCommand
    {
        public CommandChrIn(ushort value) : base(EventCommandId.E_COMID_CHR_IN, [value])
        {
        }
    }

    public class CommandMesCity : EventScriptCommand
    {
        public CommandMesCity(ushort mess_id) : base(EventCommandId.E_COMID_MES_CITY, [mess_id])
        {
        }
    }

    public class CommandMesWinClose : EventScriptCommand
    {
        public CommandMesWinClose() : base(EventCommandId.E_COMID_MES_WIN_CLOSE, [])
        {
        }
    }

    public class CommandWait : EventScriptCommand
    {
        public CommandWait(ushort value) : base(EventCommandId.E_COMID_WAIT, [value])
        {
        }
    }

}
