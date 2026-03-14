using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.Services
{
    public class FilterModel
    {
        public string Property { get; set; }
        public string Value { get; set; }
        public string Operator { get; set; }
    }

    public class Filterhelper
    {
        public static FilterModel? GetFilterValue(string filter)
        {
            var operators = new[] { ">", "<", ">=", "<=", "=", "!=", "<>" };
            var foundOperator = operators.FirstOrDefault(o => filter.IndexOf(o) >= 0);
            if (foundOperator != null)
            {
                var paramItem = filter.Split(foundOperator);
                if (paramItem.Length == 2)
                {
                    var propery = paramItem[0].Trim();
                    var value = paramItem[1].Trim();
                    return new FilterModel
                    {
                        Property = propery,
                        Value = value,
                        Operator = foundOperator
                    };
                }
            }
            return null;
        }
    }
}
