<%@ Page Language="C#" %>

<!DOCTYPE html>
<html>
<head>
    <title>DB Test</title>
</head>
<body>
<%
    try
    {
        string connStr = System.Configuration.ConfigurationManager
            .ConnectionStrings["db_MDLConnectionString"]
            .ConnectionString;

        using (var con = new System.Data.SqlClient.SqlConnection(connStr))
        {
            con.Open();
            Response.Write("✅ Database Connected Successfully");
        }
    }
    catch (Exception ex)
    {
        Response.Write("❌ DB Connection Failed<br/>");
        Response.Write(ex.Message);
    }
%>
</body>
</html>

