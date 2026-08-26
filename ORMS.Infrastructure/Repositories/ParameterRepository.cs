using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Infrastructure.Repositories
{
    public class ParameterRepository : IParameterRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ParameterRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Parameter> GetAll()
        {
            var list = new List<Parameter>();
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM tbl_param ORDER BY parameterName ASC";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(Map(reader));
                    }
                }
            }
            return list;
        }

        public Parameter GetByName(string parameterName)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM tbl_param WHERE parameterName = @name";
                    cmd.Parameters.AddWithValue("@name", parameterName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return Map(reader);
                    }
                }
            }
            return null;
        }

        public bool Add(Parameter p)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO tbl_param
                        (parameterName, parameterCode, add_text, image_check, image_left, image_top,
                         image_width, image_height, image_dir, text_check, text_left, text_top,
                         text_sign, text_separator, time, date, font, ptname, parameterID)
                        VALUES
                        (@parameterName, @parameterCode, @addText, @imageCheck, @imageLeft, @imageTop,
                         @imageWidth, @imageHeight, @imageDir, @textCheck, @textLeft, @textTop,
                         @textSign, @textSeparator, @time, @date, @font, @ptName, @formatId)";
                    BindParams(cmd, p);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Update(Parameter p)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE tbl_param SET
                            parameterCode = @parameterCode,
                            add_text = @addText,
                            image_check = @imageCheck,
                            image_left = @imageLeft,
                            image_top = @imageTop,
                            image_width = @imageWidth,
                            image_height = @imageHeight,
                            image_dir = @imageDir,
                            text_check = @textCheck,
                            text_left = @textLeft,
                            text_top = @textTop,
                            text_sign = @textSign,
                            text_separator = @textSeparator,
                            time = @time,
                            date = @date,
                            font = @font,
                            ptname = @ptName,
                            parameterID = @formatId
                        WHERE parameterName = @parameterName";
                    BindParams(cmd, p);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(string parameterName)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM tbl_param WHERE parameterName = @name";
                    cmd.Parameters.AddWithValue("@name", parameterName);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private void BindParams(SqliteCommand cmd, Parameter p)
        {
            cmd.Parameters.AddWithValue("@parameterName", p.ParameterName ?? "");
            cmd.Parameters.AddWithValue("@parameterCode", p.ParameterCode ?? "");
            cmd.Parameters.AddWithValue("@addText", p.AddText ?? "");
            cmd.Parameters.AddWithValue("@imageCheck", p.ImageCheck ? 1 : 0);
            cmd.Parameters.AddWithValue("@imageLeft", p.ImageLeft);
            cmd.Parameters.AddWithValue("@imageTop", p.ImageTop);
            cmd.Parameters.AddWithValue("@imageWidth", p.ImageWidth);
            cmd.Parameters.AddWithValue("@imageHeight", p.ImageHeight);
            cmd.Parameters.AddWithValue("@imageDir", p.ImageDir ?? "");
            cmd.Parameters.AddWithValue("@textCheck", p.TextCheck ? 1 : 0);
            cmd.Parameters.AddWithValue("@textLeft", p.TextLeft);
            cmd.Parameters.AddWithValue("@textTop", p.TextTop);
            cmd.Parameters.AddWithValue("@textSign", p.TextSign ?? "");
            cmd.Parameters.AddWithValue("@textSeparator", p.TextSeparator ?? "");
            cmd.Parameters.AddWithValue("@time", p.Time ?? "");
            cmd.Parameters.AddWithValue("@date", p.Date ?? "");
            cmd.Parameters.AddWithValue("@font", p.Font ?? "");
            cmd.Parameters.AddWithValue("@ptName", p.PtName ?? "");
            cmd.Parameters.AddWithValue("@formatId", (object)p.ParameterID ?? DBNull.Value);
        }

        private Parameter Map(IDataRecord r)
        {
            return new Parameter
            {
                ParameterName = r["parameterName"]?.ToString(),
                ParameterCode = r["parameterCode"]?.ToString(),
                AddText = r["add_text"]?.ToString(),
                ImageCheck = r["image_check"]?.ToString() == "1",
                ImageLeft = ToDouble(r["image_left"]),
                ImageTop = ToDouble(r["image_top"]),
                ImageWidth = ToDouble(r["image_width"]),
                ImageHeight = ToDouble(r["image_height"]),
                ImageDir = r["image_dir"]?.ToString(),
                TextCheck = r["text_check"]?.ToString() == "1",
                TextLeft = ToDouble(r["text_left"]),
                TextTop = ToDouble(r["text_top"]),
                TextSign = r["text_sign"]?.ToString(),
                TextSeparator = r["text_separator"]?.ToString(),
                Time = r["time"]?.ToString(),
                Date = r["date"]?.ToString(),
                Font = r["font"]?.ToString(),
                PtName = r["ptname"]?.ToString(),
                ParameterID = r["parameterID"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["parameterID"])
            };
        }

        private double ToDouble(object val)
        {
            return val == DBNull.Value || val == null ? 0 : Convert.ToDouble(val);
        }
    }
}