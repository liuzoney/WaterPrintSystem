using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace WaterPrintSystem
{
    static class General
    {
        static readonly string waterDir = "D:\\WPSys\\water\\";   //水费文件路径
        static readonly string userDir = "D:\\WPSys\\userInfo\\";  //用户文件路径
        static readonly string configDir = "D:\\WPSys\\config\\";   //配置文件路径

        /// <summary>
        /// 获取配置文件路径
        /// </summary>
        /// <returns></returns>
        public static string GetConfigDir()
        {
            if (!Directory.Exists(configDir))
            {
                Directory.CreateDirectory(configDir);
            }
            return configDir;
        }

        /// <summary>
        /// 获取水费文件路径
        /// </summary>
        /// <returns></returns>
        public static string GetWaterDir()
        {
            if (!Directory.Exists(waterDir))
            {
                Directory.CreateDirectory(waterDir);
            }
            return waterDir;
        }

        /// <summary>
        /// 获取用户名单文件路径
        /// </summary>
        /// <returns></returns>
        public static string GetUserDir()
        {
            if (!Directory.Exists(userDir))
            {
                Directory.CreateDirectory(userDir);
            }
            return userDir;
        }

        /// <summary>
        /// 获取包含所有水费文件的文件名的一个数组
        /// </summary>
        /// <returns></returns>
        public static ICollection GetAllWaterFileNames()
        {
            List<string> fileNames = new List<string>();
            DirectoryInfo di = new DirectoryInfo(GetWaterDir());
            foreach (FileInfo f in di.GetFiles())
            {
                fileNames.Add(f.Name);
            }
            return fileNames;
        }
        public static string UserPath
        {
            get { return GetUserDir() + "usi"; }
        }
        public static string ConfigPath
        {
            get { return GetConfigDir() + "config"; }
        }
        /// <summary>
        /// 获取当前的年月日，返回一个[年]、[月]、[日]的字符串
        /// </summary>
        /// <returns></returns>
        public static string NowTimes()
        {
            return DateTime.Now.ToString("yyyyMMdd");
            //return "20260610";

        }
        /// <summary>
        /// 获取某用户上一次抄表的时间，返回一个年月字符串
        /// </summary>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        public static string PreTimes(string uCode, string nowTime)
        {
            int nt = ParseInt(nowTime[..6]);
            int tm = GetTimeMargin(uCode);
            int pt = nt - tm;
            switch (tm)
            {
                case 1:
                    if (pt.ToString().Substring(4, 2) == "00") { pt = nt - 89; }
                    break;
                case 2:
                    if (pt.ToString().Substring(4, 2) == "00" || 
                        pt.ToString().Substring(4, 2) == "99") { pt = nt - 90; }
                    break;
                case 3:
                    if (pt.ToString().Substring(4, 2) == "00" || 
                        pt.ToString().Substring(4, 2) == "99" || 
                        pt.ToString().Substring(4, 2) == "98") { pt = nt - 91; }
                    break;
                case 4:
                    if (pt.ToString().Substring(4, 2) == "00" || 
                        pt.ToString().Substring(4, 2) == "99" || 
                        pt.ToString().Substring(4, 2) == "98" || 
                        pt.ToString().Substring(4, 2) == "97") { pt = nt - 92; }
                    break;
                case 6:
                    if (pt.ToString().Substring(4, 2) == "00" || 
                        pt.ToString().Substring(4, 2) == "99" || 
                        pt.ToString().Substring(4, 2) == "98" || 
                        pt.ToString().Substring(4, 2) == "97" || 
                        pt.ToString().Substring(4, 2) == "96" || 
                        pt.ToString().Substring(4, 2) == "95") { pt = nt - 94; }
                    break;
                default:
                    break;
            }
            return pt.ToString();
        }

        /// <summary>
        /// 根据用户编码获取抄表时间间隔
        /// </summary>
        /// <param name="uCode"></param>
        /// <returns></returns>
        /// 
        public static int GetTimeMargin(string uCode)
        {
            int timeMargin = 2;
            switch (GetNameByCode(uCode,out _)[1])
            {
                case "V1":
                    timeMargin = 2;
                    break;
                case "V2":
                    timeMargin = 4;
                    break;
                case "V3":
                    timeMargin = 6;
                    break;
                case "V4":
                    timeMargin = 0;
                    break;
                default:
                    break;
            }
            return timeMargin;
        }

        public static string[] GetNameByCode(string uCode,out string? warning)
        {
            string[] users = new string[4];
            Dictionary<string, string[]> uData = GetUserInfo(UserPath);
            if (uData.ContainsKey(uCode))
            {
                foreach (KeyValuePair<string, string[]> kpv in uData)
                {
                    if (kpv.Key == uCode)
                    {
                        users[0] = kpv.Value[0];
                        users[1] = kpv.Value[1];
                        users[2] = kpv.Value[2];
                        users[3] = kpv.Value[3];
                        break;
                    }
                }
            }
            else
            {
                warning = "你输入的用户不存在\n请核对后重新输入用户编码或者用户名";
                return users;
            }
            warning = string.Empty;
            return users;
        }

        public static string GetCodeByName(string name)
        {
            string uCode = string.Empty;
            Dictionary<string, string[]> users = GetUserInfo(UserPath);
            foreach (KeyValuePair<string, string[]> kpv in users)
            {
                if (kpv.Value[0] == name)
                {
                    uCode = kpv.Key;
                    break;
                }
            }
            return uCode;
        }

        public static Dictionary<string, string[]> GetUserInfo(string path)
        {
            return FileReadWrite.ReadUserInfo(path);
        }

        /// <summary>
        /// 解析时间，如果第一位是0，则只要后一位
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        /// 
        public static string ParseDate(string date)
        {
            if (date.Substring(0, 1) == "0")
            {
                date = date.Substring(1);
            }

            return date;
        }
        /// <summary>
        /// 将金额转换成汉字大写
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static string NumToChn(double d)
        {
            d = Math.Round(d, 2);
            string[] n = { "零", "壹", "贰", "叁", "肆", "伍", "陆", "柒", "捌", "玖" };
            string[] s = { "", "分", "角", "圆", "拾", "佰", "仟", "万", "拾", "佰", "仟", "亿" };
            List<string> needReplace = ["零拾", "零佰", "零仟", "零万", "零亿", "亿万", "零圆", "零零", "零角", "零分"];
            List<string> afterReplace = ["零", "零", "零", "万", "亿", "亿", "圆", "零", "", "" ];
            string rmbStart = "";
            string e = d % 1 == 0 ? "整" : "";
            string result = "";
            int k = 1;
            Int64 a = (Int64)(d * 100);
            while (a != 0)
            {
                result = n[a % 10] + s[k] + result;
                a /= 10;
                k = k < 11 ? k + 1 : 4;
            }
            string need = needReplace.FirstOrDefault(tb => result.Contains(tb))!;
            while (need != null)
            {
                int i = needReplace.IndexOf(need);
                result = result.Replace(needReplace[i], afterReplace[i]);
                need = needReplace.Where(tb => result.Contains(tb)).FirstOrDefault<string>()!;
            }
            return result == "" ? "" : rmbStart + result + e;
        }
        /// <summary>
        /// 将字符串解析成int
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static int ParseInt(string s)
        {
            if (s == string.Empty)
            {
                return 0;
            }
            int.TryParse(s.Trim(), out int intValue);
            return intValue;
        }
        /// <summary>
        /// 将字符串解析成double
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static double ParseDouble(string s)
        {
            if (s == string.Empty)
            {
                return 0;
            }
            double.TryParse(s.Trim(), out double doubleValue);
            return doubleValue;
        }

        /// <summary>
        /// 限定文本框只能输入数字
        /// </summary>
        /// <param name="e"></param>
        public static void TextBoxKeyPress(KeyPressEventArgs e,out string tips)
        {
            tips = string.Empty;
            if (e.KeyChar != '\b')
            {
                if ((e.KeyChar < '0') || (e.KeyChar > '9'))
                {
                    e.Handled = true;
                    tips = "只能输入整数！";
                }
            }
        }
        /// <summary>
        /// 将除用户编号以外的数据包装成一个字符串数组，供字典使用
        /// </summary>
        /// <returns></returns>
        public static string[] UserString(string UserName, 
                                          string UserNow, 
                                          string UserLast, 
                                          string UserConsumption, 
                                          string UserWastage, 
                                          string UserPrice, 
                                          string UserTotal, 
                                          string UserAmount, 
                                          string UserReal, 
                                          string UserRealchn, 
                                          string UserSerial, 
                                          string UserNote, 
                                          string UserGetTime)
        {
            return
            [
                UserName,
                UserNow,
                UserLast,
                UserConsumption,
                UserWastage,
                UserPrice,
                UserTotal,
                UserAmount,
                UserReal,
                UserRealchn,
                UserSerial,
                UserNote,
                UserGetTime
            ];
        }

        /// <summary>
        /// 将用户所有数据包装成一个字符串数组，供字典使用
        /// </summary>
        /// <returns></returns>
        public static string[] UserString(string UserCode,
                                          string UserName,
                                          string UserNow,
                                          string UserLast,
                                          string UserConsumption,
                                          string UserWastage,
                                          string UserPrice,
                                          string UserTotal,
                                          string UserAmount,
                                          string UserReal,
                                          string UserRealchn,
                                          string UserSerial,
                                          string UserNote,
                                          string UserGetTime)
        {
            return
            [
                    UserCode,
                    UserName,
                    UserNow,
                    UserLast,
                    UserConsumption,
                    UserWastage,
                    UserPrice,
                    UserTotal,
                    UserAmount,
                    UserReal,
                    UserRealchn,
                    UserSerial,
                    UserNote,
                    UserGetTime
            ];

        }

        public static string[] UserString(string UserName, string UserLevel, string UserTel, string UserAddress)
        {
            return [
                UserName,
                UserLevel,
                UserTel,
                UserAddress
            ];
        }

        public static DataTable CreateDataTable(Dictionary<string, string[]> us)
        {
            DataTable dt = new DataTable("UserDataTable");
            dt.Columns.Add(new DataColumn("用户编号", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("用户名", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("用户级别", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("电话", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("地址", Type.GetType("System.String")));
            foreach (KeyValuePair<string, string[]> u in us)
            {
                DataRow dr = dt.NewRow();
                dr["用户编号"] = u.Key;
                dr["用户名"] = u.Value[0];
                dr["用户级别"] = u.Value[1];
                dr["电话"] = u.Value[2];
                dr["地址"] = u.Value[3];
                dt.Rows.Add(dr);
            }
            dt.AcceptChanges();
            return dt;
        }

        public static DataTable CreateEmptyDataTable()
        {
            DataTable dt = new DataTable("UserDataTable");
            dt.Columns.Add(new DataColumn("序号", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("用户编号", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("用户名", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("本月抄表", Type.GetType("System.Int32")));
            dt.Columns.Add(new DataColumn("上月抄表", Type.GetType("System.Int32")));
            dt.Columns.Add(new DataColumn("抄表用量", Type.GetType("System.Int32")));
            dt.Columns.Add(new DataColumn("公摊损耗", Type.GetType("System.Int32")));
            dt.Columns.Add(new DataColumn("收费用量", Type.GetType("System.Int32")));
            dt.Columns.Add(new DataColumn("单价", Type.GetType("System.Double")));
            dt.Columns.Add(new DataColumn("金额", Type.GetType("System.Double")));
            dt.Columns.Add(new DataColumn("实付金额", Type.GetType("System.Double")));
            dt.Columns.Add(new DataColumn("金额大写", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("序列号", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("备注", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("抄表时间", Type.GetType("System.String")));
            return dt;
        }
    }
}
