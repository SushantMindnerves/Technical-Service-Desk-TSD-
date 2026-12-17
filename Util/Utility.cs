using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using TSD.Models;

namespace TSD.Util
{
    public class Utility
    {

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }


        #region convert from base64 string
        public static string ConvertFromBase64String(string inputStr)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(inputStr));
        }
        #endregion convert from base64 string


        public static string UppercaseFirstEach(string s)
        {
            char[] a = s.ToLower().ToCharArray();

            for (int i = 0; i < a.Count(); i++)
            {
                a[i] = i == 0 || a[i - 1] == ' ' ? char.ToUpper(a[i]) : a[i];

            }
            return new string(a);
        }




        public static List<RequestTicketModel> removeRepeatedRequestTicketModel(List<RequestTicketModel> originalList, List<RequestTicketModel> approverList)
        {
            foreach (RequestTicketModel requestTicketModel in originalList)
            {
                for (int i = 0; i < approverList.Count; i++)
                {
                    if (requestTicketModel.TiketId == approverList[i].TiketId)
                    {
                        approverList.RemoveAt(i);
                        break;
                    }
                }
            }
            return approverList;
        }

        public static IDictionary<string, object> ToDictionary(DataRow content)
        {
            var values = content.ItemArray;
            var columns = content
                .Table
                .Columns
                .Cast<DataColumn>()
                .Select(x => x.ColumnName);
            return values
                .Select((v, m) => new { v, m })
                .ToDictionary(
                    x => columns.ElementAt(x.m)
                    , x => (x.v == DBNull.Value ? null : x.v)
                 );
        }

        public static T MapToEntity<T>(IDictionary<string, object> source) where T : class, new()
        {
            // t - target
            T t_object = new T();
            Type t_type = t_object.GetType();

            foreach (var kvp in source)
            {
                PropertyInfo t_property = t_type.GetProperty(kvp.Key);
                if (t_property != null)
                {
                    t_property.SetValue(t_object, kvp.Value);
                }
            }
            return t_object;
        }

    }
}