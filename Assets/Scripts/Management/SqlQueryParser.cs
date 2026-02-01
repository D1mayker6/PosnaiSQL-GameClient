using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Management
{
    public class SqlQueryParser : MonoBehaviour
    {
        public static List<string> SqlOperators;

        private string _sqlQuery;
        
        private ShowOption _showOption;

        public void Initialize(ShowOption option)
        {
            _showOption = option;
            SqlOperators = ParseSqlFile();
        }

        private List<string> ParseSqlFile()
        {
            _sqlQuery = _showOption.DecryptedQueryString;
            return SplitSqlOperators(_sqlQuery);
        }

        private List<string> SplitSqlOperators(string sqlQuery)
        {
            var separators = new char[]{ ' ', '\n', '\r', '\t' };
            return sqlQuery.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();
        }

        public bool CheckOperators()
        {
            if (SqlOperators.Count == 0)
                return false;
            
            return true;
        }
    }
}