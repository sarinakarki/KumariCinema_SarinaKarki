using System;
using System.Data;
using System.Collections.Generic;

namespace Oracle.ManagedDataAccess.Client
{
    public enum OracleDbType { Varchar2, Decimal, Date }

    public class OracleConnection : IDisposable
    {
        public string ConnectionString { get; set; }
        public OracleConnection(string cs) { ConnectionString = cs; }
        public OracleCommand CreateCommand() => new OracleCommand();
        public void Open() { }
        public void Close() { }
        public void Dispose() { }
    }

    public class OracleCommand : IDisposable
    {
        public string CommandText { get; set; }
        public OracleParameterCollection Parameters { get; } = new OracleParameterCollection();

        // Minimal stub implementation used for build-time compilation only
        public int ExecuteNonQuery()
        {
            // If there are any output parameters, set a default value
            foreach (var p in Parameters.Inner)
            {
                if (p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput)
                {
                    // set numeric default
                    p.Value = 0m;
                }
            }
            return 1;
        }

        public object ExecuteScalar()
        {
            return null;
        }

        public void Dispose() { }
    }

    public class OracleParameter
    {
        public string ParameterName { get; set; }
        public OracleDbType OracleDbType { get; set; }
        public object Value { get; set; }
        public ParameterDirection Direction { get; set; } = ParameterDirection.Input;
        public OracleParameter() { }
        public OracleParameter(string name, OracleDbType type) { ParameterName = name; OracleDbType = type; }
    }

    public class OracleParameterCollection
    {
        internal readonly List<OracleParameter> Inner = new List<OracleParameter>();
        public OracleParameter Add(string name, OracleDbType type)
        {
            var p = new OracleParameter(name, type);
            Inner.Add(p);
            return p;
        }
        public OracleParameter Add(OracleParameter p)
        {
            Inner.Add(p);
            return p;
        }
    }

    public class OracleDataAdapter
    {
        private readonly OracleCommand _cmd;
        public OracleDataAdapter(OracleCommand cmd) { _cmd = cmd; }
        public int Fill(DataTable dt) { return 0; }
    }
}
