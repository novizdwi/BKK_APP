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
            var result = new ServiceResult();

            int userId = (int)Session["userId"];

            try
            {
                sellOutService = new SellOutService();

                SellOutModel model = new SellOutModel();

                model = sellOutService.GetById(userId,Id);

                string ssql = "SELECT T0.* FROM Tx_SellOut_Attachment T0 WHERE T0.Id=@Id "
                              + "AND NOT EXISTS(SELECT * FROM Tx_SellOut_Item WHERE AttachDetId=T0.DetId)"
                            ;

                var sql = PetaPoco.Sql.Builder
                    .Append(ssql,
                    new
                    {
                        Id = Id
                    }
                );

                var listModel = new List<Tx_SellOut_Attachment>();

                listModel = DbProvider.dbApp.Fetch<Tx_SellOut_Attachment>(sql);

                if (listModel.Count > 0)
                {
                    var itemList = new List<SellOut_ItemModel>();

                    for (int i = 0; i < listModel.Count; i++)
                    {
                        string strFilename = SellOutUploadControlHelper.GetFilePath(listModel[i].Guid + "_" + listModel[i].FileName);

                        var ds = new DataSet();
                        ds = Excel.ExcelToDataset(strFilename, false);
                        var tables = ds.Tables;
                        for (int t = 0; t < tables.Count; t++)
                        {
                            if (t > 0)
                            {
                                break;
                            }
                            var sheets = tables[t];
                            for (int s = 0; s < sheets.Rows.Count; s++)
                            {
                                if (s == 0)
                                {
                                    //nothing
                                }
                                else
                                {
                                    SellOut_ItemModel items = new SellOut_ItemModel();
                                    var getRows = sheets.Rows[s];

                                    items.AttachDetId = listModel[i].DetId;
                                    items.CustId = getRows.ItemArray[0].ToString();
                                    items.CustName = getRows.ItemArray[1].ToString();
                                    items.CustArea = getRows.ItemArray[2].ToString();
                                    items.CustTerritory = getRows.ItemArray[3].ToString();
                                    items.CustAddress = getRows.ItemArray[4].ToString();
                                    items.CustGroup = getRows.ItemArray[5].ToString();
                                    items.ChannelGrp = getRows.ItemArray[6].ToString();
                                    items.CustDate = DateTime.ParseExact(getRows.ItemArray[7].ToString(), "dd-MM-yyyy", null);
                                    items.CustMonth = int.Parse(getRows.ItemArray[8].ToString());
                                    items.CustYear = int.Parse(getRows.ItemArray[9].ToString());
                                    items.Branch = getRows.ItemArray[10].ToString();
                                    items.ItemCode = getRows.ItemArray[11].ToString();
                                    items.ItemName = getRows.ItemArray[12].ToString();
                                    items.SalesQty = decimal.Parse(getRows.ItemArray[13].ToString());
                                    items.Uom = getRows.ItemArray[14].ToString();
                                    if (!String.IsNullOrEmpty(getRows.ItemArray[15].ToString()))
                                    {
                                        items.SalesValGrossExPpn = decimal.Parse(getRows.ItemArray[15].ToString());
                                    }
                                    if (!String.IsNullOrEmpty(getRows.ItemArray[16].ToString()))
                                    {
                                        items.SalesValGrossInPpn = decimal.Parse(getRows.ItemArray[16].ToString());
                                    }
                                    if (!String.IsNullOrEmpty(getRows.ItemArray[17].ToString()))
                                    {
                                        items.Discount = decimal.Parse(getRows.ItemArray[17].ToString());
                                    }
                                    if (!String.IsNullOrEmpty(getRows.ItemArray[18].ToString()))
                                    {
                                        items.SalesNetExPpn = decimal.Parse(getRows.ItemArray[18].ToString(), System.Globalization.NumberStyles.Currency);
                                    }
                                    if (!String.IsNullOrEmpty(getRows.ItemArray[19].ToString()))
                                    {
                                        items.SalesNetInPpn = decimal.Parse(getRows.ItemArray[19].ToString(), System.Globalization.NumberStyles.Currency);
                                    }

                                    itemList.Add(items);
                                }

                            }
                        }
                        
                    }
                    result.Data = itemList;
                    result.Error = false;
                }
                else
                {
                    string ssql1 = "SELECT COUNT(*) FROM Tx_SellOut_Attachment T0 WHERE T0.Id=@Id "
                            ;

                    var sql1 = PetaPoco.Sql.Builder
                        .Append(ssql1,
                        new
                        {
                            Id = Id
                        }
                    );

                    int res = DbProvider.dbApp.ExecuteScalar<int>(sql1);
                    if (res > 0)
                    {
                        result.Error = true;
                        result.ErrorMessage = "All your files was imported";
                    }
                    else
                    {
                        result.Error = true;
                        result.ErrorMessage = "No files uploaded";
                    }
                    
                }
                
            }
            catch (Exception ex)
            {
                result.Error = true;
                result.ErrorMessage = ex.Message;
            }

            return JsonConvert.SerializeObject(result);
        }

    }


}