using System;
using System.Collections.Generic;
using System.Linq;

namespace Management
{
    public static class SqlQueryParser
    {
        public static List<string> Parse(string sqlQuery)
        {
            if (string.IsNullOrWhiteSpace(sqlQuery))
                return new List<string>();

            var separators = new[] { ' ', '\n', '\r', '\t' };

            return sqlQuery
                .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();
        }
    }
}