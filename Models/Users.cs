namespace INFASS_ACT_1.Models
{
    public class User
    {

        //INSERT SQL
        public string _insert(string[] columnNames, string[] fieldValues, string tableName)
        {
            string sqlQuery = "INSERT INTO " + tableName + " (";

            for (int columnIndex = 0; columnIndex < columnNames.Length; columnIndex++)
            {
                sqlQuery += columnNames[columnIndex];

                if (columnIndex < columnNames.Length - 1)
                {
                    sqlQuery += ",";
                }
            }

            sqlQuery += ") VALUES (";

            for (int valueIndex = 0; valueIndex < fieldValues.Length; valueIndex++)
            {
                sqlQuery += "'" + fieldValues[valueIndex] + "'";

                if (valueIndex < fieldValues.Length - 1)
                {
                    sqlQuery += ", ";
                }
            }

            sqlQuery += ");";

            return sqlQuery;
        }


        //UPDATE SQL
        public string _update(string[] columnNames, string[] fieldValues, string tableName, string conditionColumn, string conditionValue)
        {
            string sqlQuery = "UPDATE " + tableName + " SET ";


            for (int columnIndex = 0; columnIndex < columnNames.Length; columnIndex++)
            {
                sqlQuery += columnNames[columnIndex] + " = '" + fieldValues[columnIndex] + "'";

                if (columnIndex < columnNames.Length - 1)
                {
                    sqlQuery += ", ";
                }
            }


            sqlQuery += " WHERE " + conditionColumn + " = '" + conditionValue + "';";

            return sqlQuery;
        }

        public string _delete(string tableName, string conditionColumn, string conditionValue)
        {


            string sqlQuery = "DELETE FROM " + tableName + " WHERE " + conditionColumn + " = '" + conditionValue + "';";
            return sqlQuery;
        }


        public string _view(string tableName)
        {
            string sqlQuery = "SELECT * FROM " + tableName + ";";
            return sqlQuery;
        }
    }
}
