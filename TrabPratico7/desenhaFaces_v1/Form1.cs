using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO; // para usar as streams
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace desenhaFaces_v1
{
    public partial class Form1 : Form
    {
        private Objeto obj;
        private Pen pen1;
        private SolidBrush brush1, brush2;
        private string nomeFicheiro;
        private Font fonte;


        public Form1()
        {
            InitializeComponent();

            obj = new Objeto(pb_desenho.Width, pb_desenho.Height);

            pen1 = new Pen(CorStroke_pb.BackColor, (float)Espessura_nud.Value);
            pen1.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;// arredonda a junção das linhas
            brush1 = new SolidBrush(CorFill_pb.BackColor);
            fonte = new Font("Arial", 10);
            brush2 = new SolidBrush(Color.Blue);

            // atrbuir a pen e o brush ao objecto
            obj.SetCores(pen1, brush1);

        }

        private void pb_desenho_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            String s1 = "Numero Total de Faces: " + obj.numeroTotalFaces;
            String s2 = "Numero de Faces Visiveis: " + obj.numeroDeFaces;
            String s3 = "Nome do Modelo: " + obj.nome;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            escolheFigura(g);

            if (obj != null)
            {
                obj.Desenha(g, tb_transx.Value, tb_transy.Value, tb_transz.Value, Rotx_tb.Value, Roty_tb.Value, Rotz_tb.Value, Zoom_tb.Value);
            }

            g.DrawString(s1, fonte, brush2, 20, 20);
            g.DrawString(s2, fonte, brush2, 20, 40);
            g.DrawString(s3, fonte, brush2, 20, 60);
        }

        private void escolheFigura(Graphics g)
        {
            SetCores();
            g.Clear(this.pb_desenho.BackColor);
            int id = this.listBox1.SelectedIndex;
            switch (id) //switch do id -----> define qual o objeto a desenhar tendo em cont a a escolha do utilizador
            {
                case 0:
                    obj.GetVertices3D().Clear();
                    obj.GetIndicesFaces().Clear();
                    obj.GetNumvPorFace().Clear();
                    obj.InicializaObjeto();
                    obj.Cubo();
                    SetNomeString();
                    SetCores();
                    if (cb_wireframe.Checked)
                    {
                        obj.SetWireframe();
                    }
                    if (cb_backface.Checked)
                    {
                        obj.SetBackFaceCullling();
                    }
                    if (cb_BoudingBox.Checked)
                    {
                        obj.SetBoundingBox();
                    }
                    break;
                case 1:
                    obj.GetVertices3D().Clear();
                    obj.GetIndicesFaces().Clear();
                    obj.GetNumvPorFace().Clear();
                    obj.InicializaObjeto();
                    obj.Tetraedro();
                    SetNomeString();
                    SetCores();
                    if (cb_wireframe.Checked)
                    {
                        obj.SetWireframe();
                    }
                    if (cb_backface.Checked)
                    {
                        obj.SetBackFaceCullling();
                    }
                    if (cb_BoudingBox.Checked)
                    {
                        obj.SetBoundingBox();
                    }
                    break;
                case 2:
                    obj.GetVertices3D().Clear();
                    obj.GetIndicesFaces().Clear();
                    obj.GetNumvPorFace().Clear();
                    obj.InicializaObjeto();
                    obj.PrismaHexag();
                    SetNomeString();
                    SetCores();
                    if (cb_wireframe.Checked)
                    {
                        obj.SetWireframe();
                    }
                    if (cb_backface.Checked)
                    {
                        obj.SetBackFaceCullling();
                    }
                    if (cb_BoudingBox.Checked)
                    {
                        obj.SetBoundingBox();
                    }
                    break;
                case 3:
                    obj.GetVertices3D().Clear();
                    obj.GetIndicesFaces().Clear();
                    obj.GetNumvPorFace().Clear();
                    obj.InicializaObjeto();
                    obj.TroncoCone((float)altura_nud.Value, (float)raio_nud.Value, (float)nFaces_nud.Value);
                    obj.SetNomeObj("Tronco do Cone");
                    SetCores();
                    if (cb_wireframe.Checked)
                    {
                        obj.SetWireframe();
                    }
                    if (cb_backface.Checked)
                    {
                        obj.SetBackFaceCullling();
                    }
                    if (cb_BoudingBox.Checked)
                    {
                        obj.SetBoundingBox();
                    }
                    break;
            }
        }

        public void SetNomeString()
        {
            if (obj.numeroTotalFaces == 6)
            {
                obj.SetNomeObj("Cubo");
            }
            else if (obj.numeroTotalFaces == 4)
            {
                obj.SetNomeObj("Tetraedro");
            }
            else if (obj.numeroTotalFaces == 8)
            {
                obj.SetNomeObj("Prisma Hexagonal");
            }
            else if (obj.numeroTotalFaces > 8)
            {
                obj.SetNomeObj("Tronco do Cone");
            }
        }

        private void SetCores() //para atualizar a classe objeto com os atributos da pen e brush que foram escolhidos no form
        {
            if (pen1 != null && brush1 != null)
            {
                pen1.Color = CorStroke_pb.BackColor;
                pen1.Width = (float)Espessura_nud.Value;
                brush1.Color = CorFill_pb.BackColor;
                obj.SetCores(pen1, brush1);//atribui as cores escolhidas no form às variáveis na classe
            }
        }

        private void cb_wireframe_CheckedChanged(object sender, EventArgs e)
        {
            if (obj != null)
            {
                obj.SetWireframe();
                this.pb_desenho.Invalidate();
            }
        }

        private void Espessura_nud_ValueChanged(object sender, EventArgs e)
        {
            if (obj != null)
            {
                SetCores();
                this.pb_desenho.Invalidate();

            }
        }

        private void CorStroke_btn_Click(object sender, EventArgs e)
        {
            ColorDialog dialogo = new ColorDialog();
            dialogo.Color = this.CorStroke_pb.BackColor;
            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                this.CorStroke_pb.BackColor = dialogo.Color;
                if (obj != null)
                {
                    SetCores();
                    this.pb_desenho.Invalidate();
                }
            }
        }

        private void CorFill_btn_Click(object sender, EventArgs e)
        {
            ColorDialog dialogo = new ColorDialog();
            dialogo.Color = this.CorFill_pb.BackColor;
            if (dialogo.ShowDialog() == DialogResult.OK)
            {

                this.CorFill_pb.BackColor = dialogo.Color;
                if (obj != null)
                {
                    SetCores();
                    this.pb_desenho.Invalidate();
                }
            }
        }

        private void tb_transy_ValueChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void tb_transx_ValueChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void tb_transz_ValueChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Funcionalidade ainda não implementada!\n");

            Stream str;
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Text files (*.txt)|*.txt|All files(*.*)|*.*";
            fileDialog.RestoreDirectory = true;

            if (fileDialog.ShowDialog() == DialogResult.OK)

                try
                {
                    if ((str = fileDialog.OpenFile()) != null)
                    {

                        using (str)
                        {
                            if (obj != null)
                            {
                                // se vamos querer usar o mesmo obj para os dados lidos a partir do ficheiro, temos de remover dos arraylist os dados do objeto anterior

                                obj.GetVertices3D().Clear();
                                obj.GetIndicesFaces().Clear();
                                obj.GetNumvPorFace().Clear();
                                obj.SetObjeto(this.pb_desenho.Width, this.pb_desenho.Height, str); //lê o novo objeto a partir de ficheiro
                            }

                            nomeFicheiro = fileDialog.SafeFileName;

                            SetCores(); // atualizar a classe objeto com os atributos da pen e brush que foram escolhidos no form
                            SetNomeString();

                            if (cb_wireframe.Checked)
                            {
                                obj.SetWireframe();
                            }

                            this.pb_desenho.Invalidate();

                        }
                    }
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Erro: Não foi possível ler o ficheiro\n" + ex.Message);
                }

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Trabalho Prático de CG\n" + "João Miranda & Leonardo Andrade & Miguel Cruzeiro\n");
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (obj != null)
            {
                obj.SetJanela(this.pb_desenho.Width, this.pb_desenho.Height);
                this.pb_desenho.Invalidate();
            }
        }

        private void Rotx_tb_ValueChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void Roty_tb_ValueChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void Rotz_tb_ValueChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void Zoom_tb_ValueChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.pb_desenho.Invalidate();
        }

        private void cb_prespetiva_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_prespetiva.Checked == true)
                cb_paralela.Checked = false;
            if (obj != null)
            {
                obj.setPerspetiva();
                this.pb_desenho.Invalidate();
            }
        }

        private void cb_paralela_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_paralela.Checked == true)
                cb_prespetiva.Checked = false;
            if (obj != null)
            {
                obj.setParalela();
                this.pb_desenho.Invalidate();
            }
        }

        private void abrirFicheiroObjToolStripMenuItem_Click(object sender, EventArgs e)
        {


            Stream str;
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Obj files (*.obj)|*.obj|All files (*.*)|*.*";
            fileDialog.RestoreDirectory = true;

            if (fileDialog.ShowDialog() == DialogResult.OK)

                try
                {
                    if ((str = fileDialog.OpenFile()) != null)
                    {

                        using (str)
                        {
                            if (obj != null)
                            {
                                // se vamos querer usar o mesmo obj para os dados lidos a partir do ficheiro, temos de remover dos arraylist os dados do objeto anterior

                                obj.GetVertices3D().Clear();
                                obj.GetIndicesFaces().Clear();
                                obj.GetNumvPorFace().Clear();
                                obj.setObjectoOBJ(this.pb_desenho.Width, this.pb_desenho.Height, str); //lê o novo objeto a partir de ficheiro
                            }

                            nomeFicheiro = fileDialog.SafeFileName;

                            SetCores(); // atualizar a classe objeto com os atributos da pen e brush que foram escolhidos no form
                            SetNomeString();

                            if (cb_wireframe.Checked)
                            {
                                obj.SetWireframe();
                            }

                            this.pb_desenho.Invalidate();

                        }
                    }
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Erro: Não foi possível ler o ficheiro\n" + ex.Message);
                }
        }

        private void resetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (obj != null)
            {
                tb_transx.Value = 0;
                tb_transy.Value = 0;
                tb_transz.Value = -25;
                Rotx_tb.Value = 0;
                Roty_tb.Value = 0;
                Rotz_tb.Value = 0;
                Zoom_tb.Value = 1;
                Espessura_nud.Value = 0;
                cb_backface.Checked = false;
                cb_wireframe.Checked = false;

                this.pb_desenho.Invalidate();
            }
        }

        private void cb_BoudingBox_CheckedChanged(object sender, EventArgs e)
        {
            if (obj != null)
            {
                obj.SetBoundingBox();
                this.pb_desenho.Invalidate();
            }
        }

        private void raio_nud_ValueChanged(object sender, EventArgs e)
        {
            if (obj != null)
            {
                this.pb_desenho.Invalidate();

            }
        }

        private void altura_nud_ValueChanged(object sender, EventArgs e)
        {
            if (obj != null)
            {
                this.pb_desenho.Invalidate();

            }
        }

        private void nFaces_nud_ValueChanged(object sender, EventArgs e)
        {
            if (obj != null)
            {
                this.pb_desenho.Invalidate();

            }
        }

        private void cb_backface_CheckedChanged(object sender, EventArgs e)
        {
            if (obj != null)
            {
                obj.SetBackFaceCullling();
                this.pb_desenho.Invalidate();
            }
        }
    }
}
