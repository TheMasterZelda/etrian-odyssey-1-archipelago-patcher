using etrian_odyssey_ap_patcher.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace etrian_odyssey_ap_patcher.EtrianOdyssey.Data
{
    public class FEnemyData0
    {
        public class Coordinate
        {
            public int X; 
            public int Y;

            public override string ToString()
            {
                return $"{X},{Y}";
            }
        }

        public FEnemyData0(byte[] data)
        {
            originalData = data;

            enemy_id = BitConverter.ToUInt32(data, 0x0);

            unknown_04 = BitConverter.ToUInt32(data, 0x4);

            coord1 = new Coordinate();
            coord2 = new Coordinate();
            coord3 = new Coordinate();
            Coordinate[] coords = new Coordinate[]
            {
                coord1,
                coord2,
                coord3
            };

            for (int i = 0; i < 3; i++)
            {
                coords[i].X = BitConverter.ToInt32(data, 0x08 + i * 8);
                coords[i].Y = BitConverter.ToInt32(data, 0x08 + 4 + i * 8);
            }

            unknown_20 = BitConverter.ToUInt32(data, 0x20);
            unknown_24 = BitConverter.ToUInt32(data, 0x24);
            unknown_28 = BitConverter.ToUInt16(data, 0x28);
            unknown_2A = BitConverter.ToUInt16(data, 0x2A);
            unknown_2C = BitConverter.ToUInt16(data, 0x2C);
            unknown_2E = BitConverter.ToUInt16(data, 0x2E);

            unknown_30 = BitConverter.ToUInt32(data, 0x30);
            unknown_34 = BitConverter.ToUInt16(data, 0x34);
            unknown_36 = BitConverter.ToUInt16(data, 0x36);
            unknown_38 = BitConverter.ToUInt16(data, 0x38);
            unknown_3A = BitConverter.ToUInt16(data, 0x3A);
            unknown_3C = BitConverter.ToUInt32(data, 0x3C);
            unknown_44 = BitConverter.ToUInt32(data, 0x44);

            unknown_80 = new int[6];
            unknown_A0 = new int[6];
            for (int i = 0; i < 6; i++)
            {
                unknown_80[i] = BitConverter.ToInt32(data, 0x80 + i * 4);
                unknown_A0[i] = BitConverter.ToInt32(data, 0xA0 + i * 4);
            }

            respawn_timer = data[0xEC];


            everything_else = string.Join(' ', data.Skip(0x20).ToArray().Select(s => s.ToString("X2")));
        }
        private readonly byte[] originalData;

        public byte[] Save()
        {
            byte[] data = (byte[])originalData.Clone();

            ByteUtil.Write(data, 0x28, unknown_28);

            return data;
        }

        public override string ToString()
        {
            return $"{enemy_name} B{floor_number}F";
        }

        // External data
        public string enemy_name;
        public int floor_number;

        // 0x00-0x03
        public uint enemy_id;

        // 0x04-0x07
        public uint unknown_04; // Initial Facing Direction

        // 0x08-0x1F
        public Coordinate coord1;
        public Coordinate coord2;
        public Coordinate coord3;

        // 20-23
        public uint unknown_20;
        public uint unknown_24;
        public ushort unknown_28;
        public ushort unknown_2A;
        public ushort unknown_2C;
        public ushort unknown_2E;
        public uint unknown_30;
        public ushort unknown_34;
        public ushort unknown_36;
        public ushort unknown_38;
        public ushort unknown_3A;
        public uint unknown_3C;
        public uint unknown_40;
        public uint unknown_44;

        // 0x80-0x97
        public int[] unknown_80;

        // 0xA0-0xB7
        public int[] unknown_A0;

        // 0xEC
        public byte respawn_timer;


        public string everything_else;
    }
}
