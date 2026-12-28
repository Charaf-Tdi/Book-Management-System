

using Microsoft.Data.SqlClient;
using System.Data;


namespace Book_Management_System
{
    public partial class Form1 : Form
    {
        SqlConnection cn = new SqlConnection(@"data Source=DESKTOP-A6LBESD;initial Catalog=mydatabase;Integrated security=true;TrustServerCertificate=True;");
        SqlDataAdapter da;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        //  DataTable dt = new DataTable();
        public Form1()
        {

            InitializeComponent();


            filldatagridview();
        }
        void filldatagridview()
        {
            dt.Clear();
            cmd = new SqlCommand("selectbooks", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            // this.datagrid
            this.dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                cmd = new SqlCommand("insertbook", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@id", SqlDbType.NVarChar, 50);
                param[0].Value = text_id.Text;
                param[1] = new SqlParameter("@title", SqlDbType.NVarChar, 50);
                param[1].Value = text_title.Text;
                param[2] = new SqlParameter("@author", SqlDbType.NVarChar, 50);
                param[2].Value = text_author.Text;
                param[3] = new SqlParameter("@pubisch_date", SqlDbType.DateTime);
                param[3].Value = date_p.Text;
                param[4] = new SqlParameter("@pages", SqlDbType.Int);
                param[4].Value = text_pages.Text;
                cmd.Parameters.AddRange(param);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Aded succesfully", "add", MessageBoxButtons.OK, MessageBoxIcon.Information);
                filldatagridview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR" + ex);
            }
            finally
            {
                cn.Close();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("deletebook", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter param = new SqlParameter();
                param = new SqlParameter("@id", SqlDbType.VarChar, 50);
                param.Value = text_id.Text;
                cmd.Parameters.Add(param);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted  Succesfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                filldatagridview();

                text_id.Clear();
                text_title.Clear();
                text_author.Clear();
                text_pages.Clear();
                date_p.ResetText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR" + ex);
            }
            finally
            { cn.Close(); }



        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("updateBook", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@id", SqlDbType.NVarChar, 50);
                param[0].Value = text_id.Text;
                param[1] = new SqlParameter("@title", SqlDbType.NVarChar, 50);
                param[1].Value = text_title.Text;
                param[2] = new SqlParameter("@author", SqlDbType.NVarChar, 50);
                param[2].Value = text_author.Text;
                param[3] = new SqlParameter("@pubisch_date", SqlDbType.DateTime);
                param[3].Value = date_p.Text;
                param[4] = new SqlParameter("@pages", SqlDbType.Int);
                param[4].Value = text_pages.Text;
                cmd.Parameters.AddRange(param);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Edited succesfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                filldatagridview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR" + ex);
            }
            finally
            { cn.Close(); }




        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {

            text_id.Text = dataGridView1.CurrentRow.Cells["id"].Value.ToString();
            text_title.Text = dataGridView1.CurrentRow.Cells["title"].Value.ToString();
            text_author.Text = dataGridView1.CurrentRow.Cells["author"].Value.ToString();
            text_pages.Text = dataGridView1.CurrentRow.Cells["pages"].Value.ToString();
            date_p.Text = dataGridView1.CurrentRow.Cells["pubisch_date"].Value.ToString();




        }

        private void button1_Click(object sender, EventArgs e)
        {
            text_id.Clear();
            text_title.Clear();
            text_author.Clear();
            text_pages.Clear();
            date_p.ResetText();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("delete from books_table ", cn);
                
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted  Succesfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                filldatagridview();

                text_id.Clear();
                text_title.Clear();
                text_author.Clear();
                text_pages.Clear();
                date_p.ResetText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR" + ex);
            }
            finally
            { cn.Close(); }
        }
    }
}
