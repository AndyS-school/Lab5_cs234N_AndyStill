using MMABooksProps;
using MMABooksTools;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Security.Cryptography.X509Certificates;
using System.Text;

using MMABooksTools;
using MMABooksProps;
// *** I use an "alias" for the ado.net classes throughout my code
// When I switch to an oracle database, I ONLY have to change the actual classes here
using DBBase = MMABooksTools.BaseSQLDB;
using DBCommand = MySql.Data.MySqlClient.MySqlCommand;
using DBConnection = MySql.Data.MySqlClient.MySqlConnection;
using DBDataAdapter = MySql.Data.MySqlClient.MySqlDataAdapter;
using DBDataReader = MySql.Data.MySqlClient.MySqlDataReader;
using DBDbType = MySql.Data.MySqlClient.MySqlDbType;
using DBParameter = MySql.Data.MySqlClient.MySqlParameter;

namespace MMABooksDB
{
    public class CustomerDB : DBBase, IReadDB, IWriteDB
    {
        //*/
        public IBaseProps Create(IBaseProps p)
        {
            int rowsAffected = 0;
            CustomerProps props = (CustomerProps)p;

            DBCommand command = new DBCommand();
            command.CommandText = "usp_CustomerCreate";
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("custId", DBDbType.Int32);
            command.Parameters.Add("name_p", DBDbType.VarChar);
            command.Parameters.Add("address_p", DBDbType.VarChar);
            command.Parameters.Add("city_p", DBDbType.VarChar);
            command.Parameters.Add("state_p", DBDbType.VarChar);
            command.Parameters.Add("zipcode_p", DBDbType.VarChar);
            //... there are more parameters here
            command.Parameters[0].Direction = ParameterDirection.Output;
            command.Parameters["name_p"].Value = props.Name;
            command.Parameters["address_p"].Value = props.Address;
            command.Parameters["city_p"].Value = props.City;
            command.Parameters["state_p"].Value = props.State;
            command.Parameters["zipcode_p"].Value = props.ZipCode;
            //... and more values here

            try
            {
                rowsAffected = RunNonQueryProcedure(command);
                if (rowsAffected == 1)
                {
                    props.CustomerID = (int)command.Parameters[0].Value;
                    props.ConcurrencyID = 1;
                    return props;
                }
                else
                    throw new Exception("Unable to insert record. " + props.ToString());
            }
            catch (Exception e)
            {
                // log this error
                throw;
            }
            finally
            {
                if (mConnection.State == ConnectionState.Open)
                    mConnection.Close();
            }
        }
        public bool Delete(IBaseProps p)
        {
            CustomerProps props = (CustomerProps)p;
            int rowsAffected;

            DBCommand command = new()
            {
                CommandText = "usp_CustomerDelete",
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("custId", DBDbType.Int32);
            command.Parameters.Add("conCurrId", DBDbType.Int32);
            command.Parameters["custId"].Value = props.CustomerId;
            command.Parameters["custId"].Value = props.ConCurrID;

            try
            {
                rowsAffected = RunNonQueryProcedure(command);

                if (rowsAffected == 1) return true;
                else
                {
                    string message = "Record cannot be deleted. It has been edited by another user.";
                    throw new Exception(message);
                }
            }

            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (mConnection.State == ConnectionState.Open) mConnection.Close();
            }
        }

        public IBaseProps Retrieve(object key)
        {
            DBDataReader data = null;
            CustomerProps props = new CustomerProps();
            DBCommand command = new DBCommand();

            command.CommandText = "usp_CustomerSelect";
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("custId", DBDbType.Int32);
            command.Parameters["custId"].Value = (int)key;

            try
            {
                data = RunProcedure(command);

                if (!data.IsClosed)
                {
                    if (data.Read())
                    {
                        props.Name(data);
                    }
                }
                else
                {
                    throw new Exception("Record does not exist in the database.");
                }
                return props;
            }

            catch (Exception)
            {
                //log exeption
                throw;
            }
            finally
            {
                if (data != null)
                {
                    if (!data.IsClosed)
                        data.Close();
                }
            }
        }

        public object RetrieveAll()
        {
            List<CustomerProps> list = new List<CustomerProps>();
            DBDataReader reader = null;
            CustomerProps props;

            try
            {
                reader = RunProcedure("usp_CustomerSelectAll");
                if (!reader.IsClosed)
                {
                    while (reader.Read())
                    {
                        props = new CustomerProps();
                        props.SetState(reader);
                        list.Add(props);
                    }
                }
                return list;
            }

            catch (Exception)
            {
                //log
                throw;
            }
            finally
            {
                    if (!reader.IsClosed)
                        reader.Close();
            }
        }

        public bool Update(IBaseProps p)
        {
            int rowsAffected = 0;
            CustomerProps props = (CustomerProps)p;

            DBCommand command = new DBCommand();
            command.CommandText = "usp_CustomerUpdate";
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("custId", DBDbType.Int32);
            command.Parameters.Add("name", DBDbType.VarChar);
            command.Parameters.Add("conCurrId", DBDbType.Int32);
            command.Parameters["custID"].Value = props.CustomerId;
            command.Parameters["name"].Value = props.Name;
            command.Parameters["conCurrId"].Value = props.ConcurrencyID;

            try
            {
                rowsAffected = RunNonQueryProcedure(command);
                if (rowsAffected == 1)
                {
                    props.ConcurrencyID++;
                    return true;
                }
                else
                {
                    string message = "Record cannot be updated. It has been edited by another user.";
                    throw new Exception(message);
                }
            }
            catch (Exception e)
            {
                // log this exception
                throw;
            }
            finally
            {
                if (mConnection.State == ConnectionState.Open)
                    mConnection.Close();
            }
        }

        //*/
    }
    }

