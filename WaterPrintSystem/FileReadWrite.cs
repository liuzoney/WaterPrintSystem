using System.Collections;
using System.Collections.Generic;
using System.Data;
using MessagePack;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;

namespace WaterPrintSystem
{
    
    static class FileReadWrite
    {
        //AcceptNPOIOSMFLicense = true;
        private static readonly MessagePackSerializerOptions op = MessagePackSerializerOptions.Standard.
                                                                  WithCompression(MessagePackCompression.Lz4BlockArray);
        //public static void FileWrite<T>(T data, string path)
        //{
        //    try
        //    {
        //        using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))//文件模式必须用“追加”
        //        {
        //            byte[] mpSerialized = MessagePackSerializer.Serialize(data, op);   //对对象一个个的进行序列化
        //            byte[] byteLength = BitConverter.GetBytes(mpSerialized.Length);
        //            fs.Write(byteLength, 0, 4);  //预先写入一个表示数据长度的分隔字节（此长度分隔占用4字节），以便分隔一个个对象
        //            fs.Write(mpSerialized, 0, byteLength.Length);
        //        }  
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public static List<T> FileRead<T>(string path)
        //{
        //    List<T> list = [];
        //    if (!File.Exists(path)) { return list; }
        //    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
        //    {
        //        byte[] bufferLength = new byte[4];
        //        while (fs.Read(bufferLength, 0, 4) == 4)
        //        {
        //            int len = BitConverter.ToInt32(bufferLength, 0);
        //            byte[] dataBuffer = new byte[len];
        //            fs.Read(dataBuffer, 0, len);

        //            T obj = MessagePackSerializer.Deserialize<T>(dataBuffer);
        //            list.Add(obj);
        //        }
        //    }
        //    return list;
        //}
        /// <summary>
        /// 写入数据，传入一个用户实例和路径
        /// </summary>
        /// <param name="u">用户实例</param>
        /// <param name="path">文件路径</param>
        public static void WriteWaterData(User u, string path)
        {

            using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))  //文件模式必须用“追加”
            {
                byte[] mpSerialized = MessagePackSerializer.Serialize(u, op);   //对对象一个个的进行序列化
                fs.Write(mpSerialized, 0, mpSerialized.Length);
            }
        }
        /// <summary>
        /// 读出数据，返回一个包含所有用户实例的数组
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <returns>可变数组</returns>
        public static List<User> ReadWaterData(string path)
        {
            List<User> users = [];
            if (!File.Exists(path)) { return users; }
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                while (fs.Position < fs.Length)
                {
                    //注意，这里反序列化时，必须将文件流一个个的单独序列化，
                    //如果全部将数据读到内存里，然后再进行反序列化，那么只能得到第一个对象，其他的就得不到了
                    User u = MessagePackSerializer.Deserialize<User>(fs, op);
                    users.Add(u);
                }
            }
            return users;
        }
        /// <summary>
        /// 写入用户信息
        /// </summary>
        /// <param name="userData"></param>
        /// <param name="path"></param>
        public static void WriteUserInfo(Dictionary<string, string[]> userData, string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))  //文件模式必须用“追加”
            {
                byte[] mpSerialized = MessagePackSerializer.Serialize(userData, op);   //对对象一个个的进行序列化
                fs.Write(mpSerialized, 0, mpSerialized.Length);
            }
        }
        /// <summary>
        /// 读出数据，返回一个包含所有用户信息的字典
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <returns>字典(key:用户编码，value：用户名，用户级别，用户电话)</returns>
        public static Dictionary<string, string[]> ReadUserInfo(string path)
        {
            Dictionary<string, string[]> al = new Dictionary<string, string[]>();
            if (!File.Exists(path)) { return al; }
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                while (fs.Position < fs.Length)
                {
                    al = MessagePackSerializer.Deserialize<Dictionary<string, string[]>>(fs, op);
                }
            }
            return al;
        }

        public static void DelectFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        /// <summary>
        /// 写入基础信息，对于这种一次性写入的数据，可以进行加密
        /// </summary>
        /// <param name="configData"></param>
        /// <param name="path"></param>
        public static void WriteBase(Dictionary<string, string> configData, string path)
        {
            DelectFile(path);
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                byte[] mpSerialized = MessagePackSerializer.Serialize(configData, op);
                byte[] encrypted = AESCode.AesEncrypt(mpSerialized);   //加密
                fs.Write(encrypted, 0, encrypted.Length);
            }
        }

        public static Dictionary<string, string>? ReadBase(string path)
        {
            if (!File.Exists(path)) { return null; }
            Dictionary<string, string> configData = [];
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                while (fs.Position < fs.Length)
                {
                    byte[] buffer = new byte[1024 * 1024];
                    int readLength = fs.Read(buffer, 0, buffer.Length);
                    byte[] encData = buffer.Take(readLength).ToArray();   //先读加密块
                    byte[] decData = AESCode.AesDecrypt(encData);   //将加密块解密
                    configData = MessagePackSerializer.Deserialize<Dictionary<string, string>>(decData, op);
                }
            }
            return configData;
        }
        #region

        public static DataTable ReadExcel(string path)
        {
            DataTable dt = new DataTable();
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                IWorkbook wk = path.EndsWith(".xlsx") ? (IWorkbook)new XSSFWorkbook(fs) : new HSSFWorkbook(fs);
                ISheet sheet = wk.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                for (int i = 0; i < headerRow.LastCellNum; i++)
                {
                    dt.Columns.Add(headerRow.GetCell(i).ToString()); //将excel文件的第一行（列名）读取为临时表的列名
                }
                for (int i = 1; i <= sheet.LastRowNum; i++) //先读行
                {
                    IRow dataRow = sheet.GetRow(i);
                    DataRow dr = dt.NewRow();
                    for (int j = 0; j < dataRow.LastCellNum; j++) //再读列
                    {
                        dr[j] = dataRow.GetCell(j)?.ToString();
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        public static void WriteExcel(string path, DataGridView dgv)
        {
            FileStream fileOut = new FileStream(path, FileMode.Create, FileAccess.Write);
            IWorkbook wk = new XSSFWorkbook();
            ISheet sheet = wk.CreateSheet("sheet1");
            //sheet.SetColumnWidth(1, 12 * 256);//定义第二列的列宽为12个字符宽度
            IRow irow = sheet.CreateRow(0);
            for (int i = 0; i < dgv.ColumnCount; i++)
            {
                irow.CreateCell(i).SetCellValue(dgv.Columns[i].HeaderText.ToString()); //将列名放在第一行
            }

            for (int rowIndex = 0; rowIndex < dgv.Rows.Count; rowIndex++)
            {
                DataGridViewRow row = dgv.Rows[rowIndex];
                if (!row.IsNewRow)
                {
                    for (int colIndex = 0; colIndex < row.Cells.Count; colIndex++)
                    {
                        sheet.Cells[rowIndex + 1, colIndex].Value = row.Cells[colIndex].Value?.ToString() ?? string.Empty;
                    }
                }
            }
            wk.Write(fileOut);
            fileOut.Close();
            wk.Close();

        }
        #endregion
    }
}
