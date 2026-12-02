using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpress.Web.Mvc;
using System.Threading;
using Models;
using PetaPoco;

using System.Net;
using DevExpress.Web.ASPxUploadControl;
using Models.Transaction.SellOut;
using Models._Utils;
using System.IO;
using Models._PetaPoco;
using System.Data;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using static DevExpress.Xpo.Helpers.AssociatedCollectionCriteriaHelper;
using DevExpress.XtraReports.Serialization;

namespace Controllers.Transaction.SellOut
{
    public partial class SellOutController : BaseController
    {
        [HttpPost, ValidateInput(false)]
        public string ImportExcel_Upload(long Id)
        {
            try
            {
                sellOutService = new SellOutService();

                // 1. Semua attachment milik dokumen ini
                var sql = PetaPoco.Sql.Builder.Append(
                    "SELECT T0.* FROM Tx_SellOut_Attachment T0 WHERE T0.Id=@Id ORDER BY T0.DetId",
                    new { Id = Id });
                var attachments = DbProvider.dbApp.Fetch<Tx_SellOut_Attachment>(sql);

                if (attachments.Count == 0)
                    return JsonConvert.SerializeObject(new { Error = true, ErrorMessage = "No files uploaded" });

                // 2. Buka semua file, kumpulkan jadi satu List
                var itemList = new List<SellOut_ItemModel>();

                foreach (var att in attachments)
                {
                    string path = SellOutUploadControlHelper.GetFilePath(att.Guid + "_" + att.FileName);
                    if (!System.IO.File.Exists(path))
                        throw new Exception(string.Format("File '{0}' tidak ditemukan di server.", att.FileName));

                    var ds = Excel.ExcelToDataset(path, false);
                    if (ds.Tables.Count == 0) continue;

                    var sheet = ds.Tables[0];                      // sheet pertama saja

                    for (int s = 1; s < sheet.Rows.Count; s++)     // s = 0 adalah header
                    {
                        var c = sheet.Rows[s].ItemArray;

                        // lewati baris kosong
                        if (c.All(x => x == null || x == DBNull.Value || string.IsNullOrWhiteSpace(x.ToString())))
                            continue;

                        try
                        {
                            var items = new SellOut_ItemModel();
                            items.AttachDetId = att.DetId;
                            items.CustId = Col(c, 0);
                            items.CustName = Col(c, 1);
                            items.CustArea = Col(c, 2);
                            items.CustTerritory = Col(c, 3);
                            items.CustAddress = Col(c, 4);
                            items.CustGroup = Col(c, 5);
                            items.ChannelGrp = Col(c, 6);
                            items.CustDate = ParseDate(c[7]);
                            items.CustMonth = Col(c, 8) == "" ? items.CustDate.Value.Month : int.Parse(Col(c, 8));
                            items.CustYear = Col(c, 9) == "" ? items.CustDate.Value.Year : int.Parse(Col(c, 9));
                            items.Branch = Col(c, 10);
                            items.ItemCode = Col(c, 11);
                            items.ItemName = Col(c, 12);
                            items.SalesQty = ParseDec(Col(c, 13));
                            items.Uom = Col(c, 14);

                            if (Col(c, 15) != "") items.SalesValGrossExPpn = ParseDec(Col(c, 15));
                            if (Col(c, 16) != "") items.SalesValGrossInPpn = ParseDec(Col(c, 16));
                            if (Col(c, 17) != "") items.Discount = ParseDec(Col(c, 17));
                            if (Col(c, 18) != "") items.SalesNetExPpn = ParseDec(Col(c, 18));
                            if (Col(c, 19) != "") items.SalesNetInPpn = ParseDec(Col(c, 19));

                            if (items.CustId == "" || items.ItemCode == "")
                                throw new Exception("CustId dan ItemCode wajib diisi.");

                            itemList.Add(items);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception(string.Format("File '{0}' baris {1}: {2}", att.FileName, s + 1, ex.Message));
                        }
                    }
                }

                // 3. Insert yang belum ada (AttachDetId + CustId + ItemCode)
                int inserted = sellOutService.InsertItemFromTemplate(Id, itemList);

                return JsonConvert.SerializeObject(new
                {
                    Error = false,
                    Inserted = inserted,
                    Skipped = itemList.Count - inserted
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { Error = true, ErrorMessage = ex.Message });
            }
        }

        private static string Col(object[] a, int i)
        {
            return (i < a.Length && a[i] != null && a[i] != DBNull.Value) ? a[i].ToString().Trim() : "";
        }

        private static decimal ParseDec(string s)
        {
            return decimal.Parse(s, System.Globalization.NumberStyles.Currency);
        }

        // ParseDate(object val) yang sudah ada: biarkan apa adanya

        private static DateTime ParseDate(object val)
        {
            if (val is DateTime) return (DateTime)val;            // sel bertipe tanggal

            string s = (val ?? "").ToString().Trim();             // buang spasi di depan/belakang
            DateTime d;
            if (DateTime.TryParseExact(s,
                    new[] { "dd-MM-yyyy", "dd/MM/yyyy", "d-M-yyyy", "d/M/yyyy" },
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out d))
                return d;

            double oa;                                            // angka seri Excel
            if (double.TryParse(s, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out oa))
                return DateTime.FromOADate(oa);

            throw new Exception("Format tanggal tidak valid: '" + s + "'. Gunakan dd-MM-yyyy.");
        }

    }


}