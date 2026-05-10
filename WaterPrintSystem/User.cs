using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MessagePack;

namespace WaterPrintSystem
{
    [MessagePackObject]
    public class User
    {
        [Key(0)] public string? GetTime { get; set; }
        [Key(1)] public int Userpid { get; set; }
        [Key(2)] public required string UserCode { get; set; }
        [Key(3)] public string? UserSerial { get; set; }
        [Key(4)] public required string UserName { get; set; }
        [Key(5)] public string? UserLevel { get; set; }
        [Key(6)] public string? UserTel { get; set; }
        [Key(7)] public int UserNow { get; set; }
        [Key(8)] public int UserLast { get; set; }
        [Key(9)] public int UserConsumption { get; set; }
        [Key(10)] public int UserWastage { get; set; }
        [Key(11)] public double UserPrice { get; set; }
        [Key(12)] public int UserTotal { get; set; }
        [Key(13)] public double UserAmount { get; set; }
        [Key(14)] public double UserReal { get; set; }
        [Key(15)] public string? UserRealchn { get; set; }
        [Key(16)] public string? UserNote { get; set; }
    }
}
