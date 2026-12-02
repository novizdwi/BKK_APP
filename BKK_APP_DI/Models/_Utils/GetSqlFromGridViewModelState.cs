using DevExpress.Data;
using DevExpress.Data.Filtering;
using DevExpress.Data.Linq;
using DevExpress.Data.Linq.Helpers;
using DevExpress.Web.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using Models;
using PetaPoco;


namespace Models._Utils
{
    public class GetSqlFromGridViewModelState
    {
        public static string getSqlCriteria(GridViewModel state)
        {

            string resultCriteria = "";



            CriteriaOperator opWhere = CriteriaOperator.Parse(state.FilterExpression); //filterControl1.FilterCriteria


            string whereString = DevExpress.Data.Filtering.CriteriaToWhereClauseHelper.GetMsSqlWhere(opWhere);



            if (whereString != "")
            {
                //jika ada [AliasTbl.FieldName] kurung nya di hilangkan saja, tidak akan di kenali ketika where 
                for (int i = 0; i < state.Columns.Count; i++)
                {
                    if (state.Columns[i].FieldName.Contains("."))
                    {
                        /*
                        if (state.Columns[i].FieldName == "Tp_TicketStock___.TicketNoRaw")
                        {
                            if (state.Columns[i].FilterExpression != "")
                            {
                                CriteriaOperator opWhere1 = CriteriaOperator.Parse(state.Columns[i].FilterExpression);
                                string whereString1 = DevExpress.Data.Filtering.CriteriaToWhereClauseHelper.GetMsSqlWhere(opWhere1);

                                CriteriaOperator opWhere2;
                                if (state.Columns[i].FilterExpression.StartsWith("Not Contains"))
                                {
                                    string str1 = state.Columns[i].FilterExpression;
                                    string str2 = str1.Substring(str1.Length - (str1.Length - 12)).Replace(" ", "");

                                    opWhere2 = CriteriaOperator.Parse("Not Contains" + str2);
                                }
                                else
                                {
                                    opWhere2 = CriteriaOperator.Parse(state.Columns[i].FilterExpression.Replace(" ", ""));
                                }


                                string whereString2 = DevExpress.Data.Filtering.CriteriaToWhereClauseHelper.GetMsSqlWhere(opWhere2);

                                whereString = whereString.Replace(whereString1, whereString2);

                            } 

                        }

                        */

                        //whereString = whereString.Replace("[" + state.Columns[i].FieldName + "]", state.Columns[i].FieldName);
                        whereString = whereString.Replace("\"" + state.Columns[i].FieldName + "\"", state.Columns[i].FieldName);
                    }
                }

                //resultCriteria = "WHERE " + whereString;

                if (state.Columns.Count == 0)
                {
                    resultCriteria = "";
                }
                else
                {
                    resultCriteria = whereString;
                }

            }

            return resultCriteria;

        }

        public static string getSqlSort(GridViewModel state)
        {
            string resultSort = "";

            for (int i = 0; i < state.SortedColumns.Count; i++)
            {
                if (resultSort != "")
                {
                    resultSort = resultSort + ",";
                }
                else
                {
                    resultSort = "ORDER BY ";
                }
                if (state.SortedColumns[i].SortOrder == ColumnSortOrder.Ascending)
                {
                    if (state.SortedColumns[i].FieldName.Contains("."))
                    {
                        resultSort = resultSort + "" + state.SortedColumns[i].FieldName + " ASC";
                    }
                    else
                    {
                        resultSort = resultSort + "[" + state.SortedColumns[i].FieldName + "] ASC";
                    }

                }
                else
                {
                    if (state.SortedColumns[i].FieldName.Contains("."))
                    {
                        resultSort = resultSort + "" + state.SortedColumns[i].FieldName + " DESC";
                    }
                    else
                    {
                        resultSort = resultSort + "[" + state.SortedColumns[i].FieldName + "] DESC";
                    }

                }
            }

            return resultSort;

        }

    }
}