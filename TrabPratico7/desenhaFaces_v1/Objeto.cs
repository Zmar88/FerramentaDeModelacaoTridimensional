
//Desenho de Faces Poligonais - versão 2.0 - Aplicar translações e rotações aos objetos (o objeto deve ser definido centrado nos eixos coordenados) + leitura do objeto a partir de ficheiro

using System;
using System.Collections; //para usar o ArrayList
using System.Collections.Generic;
using System.Drawing; //para usar a pen e o brush
using System.IO; //para usar as streams
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using metodosMatriz3D; //implementa a classe Matriz3D

namespace desenhaFaces_v1
{
    class Objeto
    {
        private ArrayList vertices; // array para guardar os vértices 3D do objecto
        private ArrayList indicesFaces;// array para guardar os índices dos vértices das faces do objecto
        private ArrayList numvPorFace; // array para guardar o número de vértices por face (podemos ter faces com número diferente de vértices)

        private float larguraDesenho;// largura da janela usada para definir a largura da janela
        private float alturaDesenho; // altura da janela usada para definir a altura da janela de desenho

        private Pen penContorno; // pen usada para o contorno do objecto
        private SolidBrush brushPreenchimento; // brush usado para a cor de fundo do objecto

        private bool wireframe; // define se vai ser usado com preenchimento ou em linha de arame
        private bool boudingBox; // define se vai ser desenhada a Bouding Box
        private bool backFaceCulling; //define se vai ser usado o Back Face Culling
        bool perspetiva; //bool que define o tipo de projeção
        bool paralela; //bool que define o tipo de projeção
        public int numeroTotalFaces; //nº de faces total do objeto
        public int numeroDeFaces; //nº de faces visiveis do objeto

        public string nome;

        private Stream s; // stream para carregar os dados do ficheiro, no caso da estrutura do objeto ser lida a partir de um ficheiro
        public Objeto()
        {
            InicializaObjeto();
        }

        public void InicializaObjeto()
        {
            this.vertices = new ArrayList();
            this.indicesFaces = new ArrayList();
            this.numvPorFace = new ArrayList();

            penContorno = new Pen(Color.Black, 3);
            brushPreenchimento = new SolidBrush(Color.SteelBlue);

            this.wireframe = false; // no início é desenhado com preenchimento
            this.backFaceCulling = true;
            this.boudingBox = false;

            this.nome = "Escolha um Objeto";
            // quadrado();
            //Cubo();
            //PrismaHexag();
            //Tetraedro();

        }

        private void quadrado()
        {
            //uma face quadrada
            vertices.Add(new Vector3D(-60, -60, 60));
            vertices.Add(new Vector3D(60, -60, 60));
            vertices.Add(new Vector3D(60, 60, 60));
            vertices.Add(new Vector3D(-60, 60, 60));

            indicesFaces.Add(0);
            indicesFaces.Add(1);
            indicesFaces.Add(2);
            indicesFaces.Add(3);

            numvPorFace.Add(4);

            //System.Diagnostics.Debug.WriteLine("num vértices objeto " + indicesFaces.Count);
        }

        public void Cubo()
        {

            //vértices
            vertices.Add(new Vector3D(-60, -60, 60));  // v0
            vertices.Add(new Vector3D(60, -60, 60));   // v1
            vertices.Add(new Vector3D(-60, 60, 60));   // v2
            vertices.Add(new Vector3D(60, 60, 60));    // v3
            vertices.Add(new Vector3D(-60, 60, -60));    // v4
            vertices.Add(new Vector3D(60, 60, -60));    // v5
            vertices.Add(new Vector3D(-60, -60, -60));    // v6
            vertices.Add(new Vector3D(60, -60, -60));    // v7          

            //face da frente
            indicesFaces.Add(0);
            indicesFaces.Add(1);
            indicesFaces.Add(3);
            indicesFaces.Add(2);

            numvPorFace.Add(4);

            //face de cima
            indicesFaces.Add(2);
            indicesFaces.Add(3);
            indicesFaces.Add(5);
            indicesFaces.Add(4);

            numvPorFace.Add(4);

            //face da direita
            indicesFaces.Add(1);
            indicesFaces.Add(7);
            indicesFaces.Add(5);
            indicesFaces.Add(3);

            numvPorFace.Add(4);

            //face da esquerda
            indicesFaces.Add(0);
            indicesFaces.Add(2);
            indicesFaces.Add(4);
            indicesFaces.Add(6);

            numvPorFace.Add(4);

            //face de trás
            indicesFaces.Add(6);
            indicesFaces.Add(4);
            indicesFaces.Add(5);
            indicesFaces.Add(7);

            numvPorFace.Add(4);

            //face de baixo
            indicesFaces.Add(0);
            indicesFaces.Add(6);
            indicesFaces.Add(7);
            indicesFaces.Add(1);

            numvPorFace.Add(4);
        }


        public void Tetraedro()
        {
            //triangulo
            vertices.Add(new Vector3D(0, 60, 0));  // v0 - topo
            vertices.Add(new Vector3D(-60, -60, 60)); //v1
            vertices.Add(new Vector3D(60, -60, 60)); //v2
            vertices.Add(new Vector3D(0, -60, -60));  //v3


            //face de direita
            indicesFaces.Add(2);
            indicesFaces.Add(3);
            indicesFaces.Add(0);

            numvPorFace.Add(3);

            //face de esquerda
            indicesFaces.Add(3);
            indicesFaces.Add(1);
            indicesFaces.Add(0);

            numvPorFace.Add(3);

            //face de tras
            indicesFaces.Add(3);
            indicesFaces.Add(2);
            indicesFaces.Add(0);

            numvPorFace.Add(3);

            //face de frente
            indicesFaces.Add(1);
            indicesFaces.Add(2);
            indicesFaces.Add(0);

            numvPorFace.Add(3);


            //face de baixo
            indicesFaces.Add(3);
            indicesFaces.Add(2);
            indicesFaces.Add(1);

            numvPorFace.Add(3);
        }
        public void PrismaHexag()
        {

            //hexágono
            vertices.Add(new Vector3D(-50, -33, 50)); // v0
            vertices.Add(new Vector3D(0, -75, 50)); // v1
            vertices.Add(new Vector3D(50, -33, 50)); // v2
            vertices.Add(new Vector3D(50, 33, 50)); // v3
            vertices.Add(new Vector3D(0, 75, 50)); // v4
            vertices.Add(new Vector3D(-50, 33, 50)); // v5

            vertices.Add(new Vector3D(-50, -33, -50)); // v6
            vertices.Add(new Vector3D(0, -75, -50)); // v7
            vertices.Add(new Vector3D(50, -33, -50)); // v8
            vertices.Add(new Vector3D(50, 33, -50)); // v9
            vertices.Add(new Vector3D(0, 75, -50)); // v10 
            vertices.Add(new Vector3D(-50, 33, -50)); // v11

            //face da frente
            indicesFaces.Add(0);
            indicesFaces.Add(1);
            indicesFaces.Add(2);
            indicesFaces.Add(3);
            indicesFaces.Add(4);
            indicesFaces.Add(5);

            numvPorFace.Add(6);


            //face da trás
            indicesFaces.Add(6);
            indicesFaces.Add(7);
            indicesFaces.Add(8);
            indicesFaces.Add(9);
            indicesFaces.Add(10);
            indicesFaces.Add(11);

            numvPorFace.Add(6);


            //face da direita_cima
            indicesFaces.Add(3);
            indicesFaces.Add(9);
            indicesFaces.Add(10);
            indicesFaces.Add(4);

            numvPorFace.Add(4);

            //face da esquerda_cima
            indicesFaces.Add(4);
            indicesFaces.Add(10);
            indicesFaces.Add(11);
            indicesFaces.Add(5);

            numvPorFace.Add(4);

            //face da esquerda
            indicesFaces.Add(5);
            indicesFaces.Add(11);
            indicesFaces.Add(6);
            indicesFaces.Add(0);

            numvPorFace.Add(4);

            //face da esquerda_baixo
            indicesFaces.Add(0);
            indicesFaces.Add(6);
            indicesFaces.Add(7);
            indicesFaces.Add(1);

            numvPorFace.Add(4);

            //face da direita_baixo
            indicesFaces.Add(1);
            indicesFaces.Add(7);
            indicesFaces.Add(8);
            indicesFaces.Add(2);

            numvPorFace.Add(4);


            //face da direita
            indicesFaces.Add(2);
            indicesFaces.Add(8);
            indicesFaces.Add(9);
            indicesFaces.Add(3);

            numvPorFace.Add(4);

        }

        public void TroncoCone(float altura, float raio, float nFaces)
        {
            //hexágono
            vertices.Add(new Vector3D(-50/2 * raio, -33 / 2 * raio, altura));
            vertices.Add(new Vector3D(0 / 2 * raio, -75 / 2 * raio, altura));
            vertices.Add(new Vector3D(50 / 2 * raio, -33 / 2 * raio, altura));
            vertices.Add(new Vector3D(50 / 2 * raio, 33 / 2 * raio, altura));
            vertices.Add(new Vector3D(0 / 2 * raio, 75 / 2 * raio, altura));
            vertices.Add(new Vector3D(-50 / 2 * raio, 33 / 2 * raio, altura));

            vertices.Add(new Vector3D(-50 * raio, -33 * raio, -50));
            vertices.Add(new Vector3D(0 * raio, -75 * raio, -50));
            vertices.Add(new Vector3D(50 * raio, -33 * raio, -50));
            vertices.Add(new Vector3D(50 * raio, 33 * raio, -50));
            vertices.Add(new Vector3D(0 * raio, 75 * raio, -50));
            vertices.Add(new Vector3D(-50 * raio, 33 * raio, -50));

            //face da frente
            indicesFaces.Add(0);
            indicesFaces.Add(1);
            indicesFaces.Add(2);
            indicesFaces.Add(3);
            indicesFaces.Add(4);
            indicesFaces.Add(5);

            numvPorFace.Add(6);


            //face da trás
            indicesFaces.Add(6);
            indicesFaces.Add(7);
            indicesFaces.Add(8);
            indicesFaces.Add(9);
            indicesFaces.Add(10);
            indicesFaces.Add(11);

            numvPorFace.Add(6);


            //face da direita_cima
            indicesFaces.Add(3);
            indicesFaces.Add(9);
            indicesFaces.Add(10);
            indicesFaces.Add(4);

            numvPorFace.Add(4);

            //face da esquerda_cima
            indicesFaces.Add(4);
            indicesFaces.Add(10);
            indicesFaces.Add(11);
            indicesFaces.Add(5);

            numvPorFace.Add(4);

            //face da esquerda
            indicesFaces.Add(5);
            indicesFaces.Add(11);
            indicesFaces.Add(6);
            indicesFaces.Add(0);

            numvPorFace.Add(4);

            //face da esquerda_baixo
            indicesFaces.Add(0);
            indicesFaces.Add(6);
            indicesFaces.Add(7);
            indicesFaces.Add(1);

            numvPorFace.Add(4);

            //face da direita_baixo
            indicesFaces.Add(1);
            indicesFaces.Add(7);
            indicesFaces.Add(8);
            indicesFaces.Add(2);

            numvPorFace.Add(4);


            //face da direita
            indicesFaces.Add(2);
            indicesFaces.Add(8);
            indicesFaces.Add(9);
            indicesFaces.Add(3);

            numvPorFace.Add(4);
        }

        public void SetNomeObj(string nome)
        {
            this.nome = nome;
        }

        public string GetNomeObj()
        {
            return this.nome;
        }

        public Objeto(float largura, float altura)
        {
            SetJanela(largura, altura);
            InicializaObjeto();
        }

        public void SetJanela(float largura, float altura)
        {
            this.larguraDesenho = largura;
            this.alturaDesenho = altura;
        }


        public void SetBoundingBox()
        {
            this.boudingBox = !this.boudingBox;
        }

        public void SetWireframe()
        {
            this.wireframe = !this.wireframe;
        }

        public void SetBackFaceCullling()
        {
            this.backFaceCulling = !this.backFaceCulling;
        }

        public void SetCores(Pen penContorno, SolidBrush brushPreenchimento)
        {
            this.penContorno = penContorno;
            this.brushPreenchimento = brushPreenchimento;
        }

        public ArrayList GetVertices3D()
        {
            return this.vertices;
        }

        public ArrayList GetIndicesFaces()
        {
            return this.indicesFaces;
        }

        public ArrayList GetNumvPorFace()
        {
            return this.numvPorFace;
        }

        private ArrayList Transforma(float translacaoX, float translacaoY, float translacaoZ, float rotx, float roty, float rotz, float sclX, float sclY, float sclZ)
        {
            ArrayList res = new ArrayList(this.vertices.Count);

            foreach (Vector3D v in this.vertices)
            {
                res.Add(v.Clone());
            }

            Matriz3D mTrans = Matriz3D.translacao(translacaoX, translacaoY, translacaoZ);
            Matriz3D mRotX = Matriz3D.rotacaoX(rotx);
            Matriz3D mRotY = Matriz3D.rotacaoY(roty);
            Matriz3D mRotZ = Matriz3D.rotacaoZ(rotz);
            Matriz3D mScl = Matriz3D.escala(sclX, sclY, sclZ);

            float distToPlanoProj = 600.0f; //distância da câmara ao Plano Projeção
            Matriz3D mProjPerspetiva = Matriz3D.projPerspectiva(distToPlanoProj);
            Matriz3D mProjParalela = Matriz3D.projParalela();

            if (this.perspetiva) //se projeção perspetiva
            {                
                for (int i = 0; i < res.Count; i++)
                {
                    Vector3D v = (Vector3D)res[i];
                    v.MultiplicaporMatriz_coordHomogeneas(mTrans);
                    v.MultiplicaporMatriz_coordHomogeneas(mRotX);
                    v.MultiplicaporMatriz_coordHomogeneas(mRotY);
                    v.MultiplicaporMatriz_coordHomogeneas(mRotZ);
                    v.MultiplicaporMatriz_coordHomogeneas(mScl);
                    v.MultiplicaporMatriz_coordCartesianas(mProjPerspetiva);
                }
            }
            else //se projeção paralela
            {
                for (int i = 0; i < res.Count; i++)
                {
                    Vector3D v = (Vector3D)res[i];
                    v.MultiplicaporMatriz_coordHomogeneas(mTrans);
                    v.MultiplicaporMatriz_coordHomogeneas(mRotX);
                    v.MultiplicaporMatriz_coordHomogeneas(mRotY);
                    v.MultiplicaporMatriz_coordHomogeneas(mRotZ);
                    v.MultiplicaporMatriz_coordHomogeneas(mScl);
                    v.MultiplicaporMatriz_coordCartesianas(mProjParalela);
                }
            }
    
            return res;
        }

        private ArrayList GeraFaces(ArrayList verticesTransf)
        {
            ArrayList faces = new ArrayList();
            int k = 0;

            for (int i = 0; i < numvPorFace.Count; i++)
            {
                Face f = new Face();

                for (int j = 0; j < (int)numvPorFace[i]; j++)
                {
                    Vector3D v = (Vector3D)verticesTransf[(int)indicesFaces[k++]];
                    f.SaveVertice(v);
                }
                faces.Add(f);
            }

            return faces;
        }

        public void Desenha(Graphics g, float translacaoX, float translacaoY, float translacaoZ, float rotacaoX, float rotacaoY, float rotacaoZ, float scl)
        {
            ArrayList verticesTransf = Transforma(translacaoX, translacaoY, translacaoZ, rotacaoX, rotacaoY, rotacaoZ, scl, scl, scl);
            ArrayList faces = GeraFaces(verticesTransf);

            Rectangle BB = new Rectangle(10,40,(int)larguraDesenho, (int)alturaDesenho);

            int count1 = 0; // faces hexagonais visiveis
            int count2 = 0; // faces hexagonais totais

            int count3 = 0; // faces quadradas visiveis
            int count4 = 0; // faces quadradas totais

            int count5 = 0; // faces triangulares visiveis
            int count6 = 0; // faces triangulares totais


            for (int i = 0; i < faces.Count; i++)
            {
                Face f = (Face)faces[i];
                if (!this.backFaceCulling)
                {
                    if (f.calculaNormal().z > 0)
                    {
                        if (f.GetVerticesFace().Count == 6)
                        {
                            count1++;
                        }
                        else if (f.GetVerticesFace().Count == 4)
                        {
                            count3++;
                        }
                        else if (f.GetVerticesFace().Count == 3)
                        {
                            count5++;
                        }
                        if (!this.wireframe)
                            g.FillPolygon(brushPreenchimento, f.GetVertices2D(larguraDesenho, alturaDesenho));
                        g.DrawPolygon(penContorno, f.GetVertices2D(larguraDesenho, alturaDesenho));

                       // if (!this.boudingBox) { g.DrawRectangle(penContorno, BB); }
                        
                    }
                }

                else
                {
                    if (!this.wireframe)
                        g.FillPolygon(brushPreenchimento, f.GetVertices2D(larguraDesenho, alturaDesenho));
                    g.DrawPolygon(penContorno, f.GetVertices2D(larguraDesenho, alturaDesenho));

                   // if (!this.boudingBox) { g.DrawRectangle(penContorno, BB); }
                        
                }

                if (f.GetVerticesFace().Count == 6)
                {
                    count2++;
                }
                else if (f.GetVerticesFace().Count == 4)
                {
                    count4++;
                }
                else if (f.GetVerticesFace().Count == 3)
                {
                    count6++;
                    if (count6 > 4) count6 = 4;
                }
            }
            numeroDeFaces = count1 + count3 + count5;
            numeroTotalFaces = count2 + count4 + count6;

        }


        // métodos para a leitura do objeto a partir de um ficheiro .txt

        public Objeto(float largura, float altura, Stream s)
        {
            this.s = s;
            this.LeFicheiro();
            //this.leFicheiroOBJ();
            this.SetJanela(largura, altura);
        }
        public void SetObjeto(float largura, float altura, Stream s)
        {
            this.s = s;
            this.LeFicheiro();
            this.SetJanela(largura, altura);

        }

        private void LeFicheiro()
        {

            StreamReader readerObjeto = new StreamReader(this.s); //o StreamReader é usado em C# para definir uma stream para ler os dados do ficheiro para a aplicação 


            //colocar aqui a leitura do ficheiro que tem a estrutura do objeto (coordenadas dos vértices, índices faces, ..) para as estruturas de dados da classe Objeto

            string linha = "";
            ArrayList pontos = new ArrayList();
            ArrayList indices = new ArrayList();

            while (linha != null)
            {
                linha = readerObjeto.ReadLine(); // Lê uma linha de caracteres da stream atual e retorna os dados como uma string 
                if (linha != null)
                {
                    if (linha.StartsWith("v"))
                        pontos.Add(linha);
                    if (linha.StartsWith("f"))
                        indices.Add(linha);
                }

            }
            readerObjeto.Close();

            // extrair as coordenadas individuais dos vértices das linhas guardadas nos arraylist

            char[] separador = { ' ' }; // definir o separador: caractere espaço
            string[] coordenadas;
            foreach (string l in pontos)
            {
                coordenadas = l.Split(separador);
                this.vertices.Add(new Vector3D(float.Parse(coordenadas[1], System.Globalization.CultureInfo.InvariantCulture), float.Parse(coordenadas[2], System.Globalization.CultureInfo.InvariantCulture), float.Parse(coordenadas[3], System.Globalization.CultureInfo.InvariantCulture)));
            }

            // extrair os índices das faces, das linhas guardadas nos arraylist

            string[] indicesVertices;
            foreach (string l in indices)
            {
                indicesVertices = l.Split(separador);
                this.numvPorFace.Add(indicesVertices.Length - 1); //adicionar o nº de vértices/indices por face
                for (int i = 1; i < indicesVertices.Length; i++)
                {
                    this.indicesFaces.Add(int.Parse(indicesVertices[i]));
                }
            }

        }

        public void setObjectoOBJ(float largura, float altura, Stream s) // construtor para criar objecto a partir de um ficheiro
        {
            this.s = s;
            leFicheiroOBJ();  // função que lê a estrutura do objecto a partir de um ficheiro
            this.SetJanela(largura, altura);


        }

        private void leFicheiroOBJ()
        {
            StreamReader readerObjecto = new StreamReader(this.s);

            string linha = "";
            ArrayList pontos = new ArrayList();
            ArrayList indices = new ArrayList();

            while (linha != null)
            {
                linha = readerObjecto.ReadLine(); // Lê uma linha de caracteres da stream atual e retorna os dados como uma string 
                if (linha != null)
                {
                    if (linha.StartsWith("v "))
                        pontos.Add(linha);
                    if (linha.StartsWith("f"))
                        indices.Add(linha);
                }
            }

            readerObjecto.Close();

            // extrair as coordenadas individuais dos vértices das linhas guardadas nos arraylist
            char[] separador = { ' ' }; // definir o separador: caractere espaço
            char[] separador2 = { '/' }; // definir o separador: caractere '/'
            string[] coordenadas;
            foreach (string l in pontos)
            {
                coordenadas = l.Split(separador);
                this.vertices.Add(new Vector3D(float.Parse(coordenadas[1], System.Globalization.CultureInfo.InvariantCulture),
                float.Parse(coordenadas[2], System.Globalization.CultureInfo.InvariantCulture),
                float.Parse(coordenadas[3], System.Globalization.CultureInfo.InvariantCulture)));
            }
            string[] indicesVert;
            string[] indicesVert2;
            foreach (string l in indices)
            {
                indicesVert = l.Split(separador);
                numvPorFace.Add(indicesVert.Length - 1);//adicionar o nº de vértices/indices por face
                for (int i = 1; i < indicesVert.Length; i++)
                {
                    indicesVert2 = indicesVert[i].Split(separador2);
                    this.indicesFaces.Add(int.Parse(indicesVert2[0]) - 1);

                }
            }

        }

        public void setParalela()
        {
            this.paralela = !this.paralela;
        }

        public void setPerspetiva()
        {
            this.perspetiva = !this.perspetiva;
        }

    }
}