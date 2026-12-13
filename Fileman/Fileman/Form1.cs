using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Fileman
{
    public partial class Form1 : Form
    {
        //definindo imagens
        Image pause;
        Image play;
        Image iniciar;
        Image parede;
        Image saida;
        Image fundo;
        Image arquivo1;
        Image arquivo2;
        Image arquivo3;
        Image arquivo4;
        Image tela;
        Image telaInvertida;
        Image personagem;
        Image poder;
        Image fantasma;


        int contadorTempo;
        int pontos = 0;

        int cursorLinha = 1;
        int cursorColuna = 1;

        int fantasmaColuna = 11;
        int fantasmaLinha = 9;

        bool rodando = false;
        bool temPoder = false;

        int tempoPoder = 0;

        int aperto = 0;

        int quadradosLimpos = 0;

        // 2 mapas para ser possivel a logica de pausar o jogo, e voltar, alem de sortear os arquivos pelo mapa 
        //um mapa sendo o original e se mantendo intacno o jogo inteiro
        char[,] mapaOriginal = new char[24, 18] {
                    { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' },
                    { '#','0','1','1','1','1','#','1','1','1','1','1','1','1','1','1','5','#' },
                    { '#','1','#','1','#','1','#','1','#','1','#','1','#','1','#','#','1','#' },
                    { '#','1','#','1','#','1','1','1','#','1','#','1','#','1','#','1','1','#' },
                    { '#','1','#','1','#','1','#','#','#','1','#','1','#','1','1','1','#','#' },
                    { '#','1','#','1','#','1','1','1','1','1','#','1','#','1','#','1','1','#' },
                    { '#','1','1','1','#','1','#','#','#','1','#','1','#','1','#','#','1','#' },
                    { '#','#','#','1','1','1','#','1','1','1','#','1','#','1','#','1','1','#' },
                    { '#','5','1','1','#','1','#','1','#','#','#','1','#','1','1','1','#','#' },
                    { '#','1','#','1','#','1','#','1','1','1','1','1','1','1','#','1','1','#' },
                    { '#','1','#','1','#','1','#','#','#','1','#','1','#','1','#','#','1','#' },
                    { '#','1','#','1','#','1','1','1','#','1','#','1','#','1','#','1','1','#' },
                    { '#','1','#','1','1','1','#','1','#','1','#','1','#','1','1','1','#','#' },
                    { '#','1','#','1','#','1','#','1','#','5','#','1','#','1','#','1','1','#' },
                    { '#','1','#','1','#','1','#','1','#','1','#','1','#','1','#','#','1','#' },
                    { '#','1','#','1','#','1','#','1','#','1','#','1','#','1','1','1','1','#' },
                    { '#','1','1','1','#','1','#','1','#','1','#','1','#','#','#','#','1','#' },
                    { '#','#','#','1','#','1','1','1','1','1','1','1','1','1','1','1','1','#' },
                    { '#','1','1','1','#','#','1','#','#','#','#','1','#','#','#','#','1','#' },
                    { '#','1','#','1','1','1','1','1','1','1','1','1','1','1','1','1','1','#' },
                    { '#','1','#','1','#','#','#','#','#','1','#','#','#','#','#','#','1','#' },
                    { '#','1','#','1','1','1','#','1','1','1','#','1','1','1','1','#','1','#' },
                    { '#','5','1','1','#','1','1','1','#','1','1','1','#','#','1','1','5','#' },
                    { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' }
                };

        //o outro sendo modificavel ao decorar do jogo
        char[,] mapa = new char[24, 18] {
                    { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' },
                    { '#','0','1','1','1','1','#','1','1','1','1','1','1','1','1','1','2','#' },
                    { '#','1','#','1','#','1','#','1','#','1','#','1','#','1','#','#','1','#' },
                    { '#','1','#','1','#','1','1','1','#','1','#','1','#','1','#','1','1','#' },
                    { '#','1','#','1','#','1','#','#','#','1','#','1','#','1','1','1','#','#' },
                    { '#','1','#','1','#','1','1','1','1','1','#','1','#','1','#','1','1','#' },
                    { '#','1','1','1','#','1','#','#','#','1','#','1','#','1','#','#','1','#' },
                    { '#','#','#','1','1','1','#','1','1','1','#','1','#','1','#','1','1','#' },
                    { '#','2','1','1','#','1','#','1','#','#','#','1','#','1','1','1','#','#' },
                    { '#','1','#','1','#','1','#','1','1','1','1','1','1','1','#','1','1','#' },
                    { '#','1','#','1','#','1','#','#','#','1','#','1','#','1','#','#','1','#' },
                    { '#','1','#','1','#','1','1','1','#','1','#','1','#','1','#','1','1','#' },
                    { '#','1','#','1','1','1','#','1','#','1','#','1','#','1','1','1','#','#' },
                    { '#','1','#','1','#','1','#','1','#','2','#','1','#','1','#','1','1','#' },
                    { '#','1','#','1','#','1','#','1','#','1','#','1','#','1','#','#','1','#' },
                    { '#','1','#','1','#','1','#','1','#','1','#','1','#','1','1','1','1','#' },
                    { '#','1','1','1','#','1','#','1','#','1','#','1','#','#','#','#','1','#' },
                    { '#','#','#','1','#','1','1','1','1','1','1','1','1','1','1','1','1','#' },
                    { '#','1','1','1','#','#','1','#','#','#','#','1','#','#','#','#','1','#' },
                    { '#','1','#','1','1','1','1','1','1','1','1','1','1','1','1','1','1','#' },
                    { '#','1','#','1','#','#','#','#','#','1','#','#','#','#','#','#','1','#' },
                    { '#','1','#','1','1','1','#','1','1','1','#','1','1','1','1','#','1','#' },
                    { '#','2','1','1','#','1','1','1','#','1','1','1','#','#','1','1','2','#' },
                    { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' }
                };
        public Form1()
        {
            InitializeComponent();

            //reconhecer teclas do teclado
            this.KeyPreview = true;


            //obrigando o pbxMapa ter exatamente 720x540
            pbxMapa.Size = new Size(720, 540);


            //travar redimencionamento e maximização
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            //definindo imagens
            pause = Image.FromFile("../../src/botaoPause.png");
            play = Image.FromFile("../../src/botaoPlay.png");
            iniciar = Image.FromFile("../../src/botaoPlay.png");
            parede = Image.FromFile("../../src/parede.png"); 
            saida = Image.FromFile("../../src/saida.png");
            fundo = Image.FromFile("../../src/fundo.png");
            arquivo1 = Image.FromFile("../../src/arquivo1-meio.png");
            arquivo2 = Image.FromFile("../../src/arquivo2-meio.png");
            arquivo3 = Image.FromFile("../../src/arquivo3-meio.png");
            arquivo4 = Image.FromFile("../../src/arquivo4-meio.png");
            tela = Image.FromFile("../../src/tela.png");
            telaInvertida = Image.FromFile("../../src/tela-invertida.png");
            poder = Image.FromFile("../../src/poder.png");
            personagem = Image.FromFile("../../src/personagem.png");
            fantasma = Image.FromFile("../../src/virus.png");

            //defininfo imagens de botoes e fundos
            this.BackgroundImage = fundo;
            
            btnComecar.Image = iniciar;
            btnSair.Image = saida;

            sortearArquivos();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            aperto = 0;
            contadorTempo--;

            lblTempo.Text = "TEMPO: " + (contadorTempo/4).ToString();
            lblPontos.Text = "PONTOS: " + (pontos*10).ToString();

            if (rodando)
            {
                MoverFantasma();
            }

            if (contadorTempo == 0 )
            {
                derrota();
            }
            else if(mapaLimpo())
            {
                timer1.Enabled = false;
                lblTempo.Text = "VOCE GANHOU";
                btnComecar.Image = iniciar;
                rodando = false;
            }

            if (temPoder)
            {
                tempoPoder--;

                if (tempoPoder <= 0)
                {
                    temPoder = false;
                }
            }

            pbxMapa.Invalidate();
        }

        private void btnComecar_Click(object sender, EventArgs e)
        {

            if (btnComecar.Image == iniciar)
            {
                timer1.Enabled = true;
                timer2.Enabled = true;
                contadorTempo = 250;
                //btnComecar.Text = "Pausar";
                btnComecar.Image = pause;
                cursorColuna = 1;
                cursorLinha = 1;
                fantasmaColuna = 11;
                fantasmaLinha = 9;
                rodando = true;
                Array.Copy(mapaOriginal, mapa, mapaOriginal.Length);
                sortearArquivos();
                temPoder = false;
                tempoPoder = 0;
                pontos = 0;
            }

            else if (btnComecar.Image == play)
            {
                timer1.Enabled = true;
                timer2.Enabled = true;
                btnComecar.Image = pause;
                rodando = true;

            }

            else if (btnComecar.Image == pause)
            {
                timer1.Enabled = false;
                timer2.Enabled = false;
                btnComecar.Image = play;
                rodando = false;

            }

            
        }

        private void pbxMapa_Paint(object sender, PaintEventArgs e)
        {

            //width:  728
            //heigth: 568

            // DEFINIR A COR DE PINTURA DA BORDA
            //  COR Blue COM LARGURA 1
            //Pen pen = new Pen(Color.Blue, 1);

            // DEFINIR UMA COR DE PINTURA
            //SolidBrush bs = new SolidBrush(Color.Blue);

            // DESENHAR UM RETANGULO (pen, col, lin, largura, altura);
            //e.Graphics.DrawRectangle(pen, 10, 40, 20, 50);

            // PINTAR UM RETANGULO (pen, col, lin, largura, altura);
            //e.Graphics.FillRectangle(bs, 10, 40, 20, 50);



            //Pen pen2 = new Pen(Color.Green, 1);
            //SolidBrush bs2 = new SolidBrush(Color.DarkGreen);

            //e.Graphics.DrawEllipse(pen2, 60, 10, 70, 30);
            //e.Graphics.FillEllipse(bs2, 60, 10, 70, 30);


            //Pen pen3 = new Pen(Color.CadetBlue, 1);
            //SolidBrush bs3 = new SolidBrush(Color.YellowGreen);
            //e.Graphics.DrawRectangle(pen3, col, lin, 20, 20);
            //e.Graphics.FillRectangle(bs3, col, lin, 20, 20);


            //SolidBrush parede1 = new SolidBrush(Color.Black);
            //SolidBrush parede2 = new SolidBrush(Color.Yellow);

            //desenhando a imagem de fundo da tela
            e.Graphics.DrawImage(tela, 0, 0, 720, 540);

            personagem = Image.FromFile("../../src/personagem.png");
            fantasma = Image.FromFile("../../src/virus.png");

            SolidBrush vazio = new SolidBrush(Color.FromArgb(0, 0, 0, 0));
            //SolidBrush vazio = new SolidBrush(Color.White);
            //SolidBrush poder = new SolidBrush(Color.Coral);

            //iniciando cursor
            //SolidBrush personagem = new SolidBrush(Color.Red);
            //SolidBrush fantasma = new SolidBrush(Color.Cyan);

            if (temPoder == true)
            {
                e.Graphics.DrawImage(telaInvertida, 0, 0, 720, 540);
                personagem = Image.FromFile("../../src/personagem-poder.png");
                fantasma = Image.FromFile("../../src/virus-poder.png");
                //parede = new SolidBrush(Color.Red);
                //parede2 = new SolidBrush(Color.Green);
                // poder = new SolidBrush(Color.Cyan);
                //personagem = new SolidBrush(Color.BlanchedAlmond);
                //fantasma = new SolidBrush(Color.DarkMagenta);

            }

            //se tiver mais de 2 apertos por tick muda a cor do personagem "desvio"
            if (aperto > 2)
            {
                personagem = Image.FromFile("../../src/personagem-desvio.png");
            }

            //percorre o mapa inteiro e desenha de acordo com o numero de cada quadrado
            for (int i = 0; i < 24; i++)
            {
                for (int j = 0; j < 18; j++)
                {
                    if (mapa[i, j] == '#')
                    {
                        e.Graphics.FillRectangle(vazio, i * 30, j * 30, 30, 30);
                        //e.Graphics.DrawImage(parede, i * 30, j * 30, 30, 30);
                    }
                    else if (mapa[i, j] == '0')
                    {
                        e.Graphics.FillRectangle(vazio, i * 30, j * 30, 30, 30);
                    }

                    else if (mapa[i, j] == '1')
                    {
                        e.Graphics.DrawImage(arquivo1, i * 30, j * 30, 30, 30);
                    }

                    else if (mapa[i, j] == '2')
                    {
                        e.Graphics.DrawImage(arquivo2, i * 30, j * 30, 30, 30);
                    }

                    else if (mapa[i, j] == '3')
                    {
                        e.Graphics.DrawImage(arquivo3, i * 30, j * 30, 30, 30);
                    }

                    else if (mapa[i, j] == '4')
                    {
                        e.Graphics.DrawImage(arquivo4, i * 30, j * 30, 30, 30);
                    }
                    else if (mapa[i, j] == '5')
                    {
                        //e.Graphics.FillRectangle(poder, i * 30, j * 30, 30, 30);
                        e.Graphics.DrawImage(poder, i * 30, j * 30, 30, 30);
                    }
                }
            }


            //iniciando cursor

            e.Graphics.DrawImage(personagem, cursorLinha * 30, cursorColuna * 30, 30, 30);

            e.Graphics.DrawImage(fantasma, fantasmaLinha * 30, fantasmaColuna * 30, 30, 30);

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!rodando)
            {
                return;
            }

            if (e.KeyCode == Keys.W)
            {
                if (mapa[cursorLinha, cursorColuna - 1] != '#')
                {
                    cursorColuna--;

                    if (mapa[cursorLinha, cursorColuna] == '5')
                    {
                        temPoder = true;
                        tempoPoder = 30;
                    }

                    pontos += int.Parse(mapa[cursorLinha, cursorColuna].ToString());
                    mapa[cursorLinha, cursorColuna] = '0';
                }
            }
            else if (e.KeyCode == Keys.A)
            {
                if (mapa[cursorLinha - 1, cursorColuna] != '#')
                {
                    cursorLinha--;

                    if (mapa[cursorLinha, cursorColuna] == '5')
                    {
                        temPoder = true;
                        tempoPoder = 30;
                    }

                    pontos += int.Parse(mapa[cursorLinha, cursorColuna].ToString());
                    mapa[cursorLinha, cursorColuna] = '0';
                }
            }
            else if (e.KeyCode == Keys.S)
            {
                if (mapa[cursorLinha, cursorColuna + 1] != '#')
                {
                    cursorColuna++;

                    if (mapa[cursorLinha, cursorColuna] == '5')
                    {
                        temPoder = true;
                        tempoPoder = 30;
                    }

                    pontos += int.Parse(mapa[cursorLinha, cursorColuna].ToString());
                    mapa[cursorLinha, cursorColuna] = '0';
                }
            }
            else if (e.KeyCode == Keys.D)
            {
                if (mapa[cursorLinha + 1, cursorColuna] != '#')
                {
                    cursorLinha++;

                    if (mapa[cursorLinha, cursorColuna] == '5')
                    {
                        temPoder = true;
                        tempoPoder = 30;
                    }


                    pontos += int.Parse(mapa[cursorLinha, cursorColuna].ToString());
                    mapa[cursorLinha, cursorColuna] = '0';
                }
            }


            aperto++;

            if (temPoder && fantasmaColuna == cursorColuna && fantasmaLinha == cursorLinha)
            {
                pontos += 500;
                fantasmaColuna = 11;
                fantasmaLinha = 9;
            }

            pbxMapa.Invalidate();
        }

        private void MoverFantasma()
        {
            if (!temPoder && cursorLinha == fantasmaLinha && cursorColuna == fantasmaColuna)
            {
                derrota();
                return;
            }

            int[,] visitado = new int[24, 18]; // marca casas ja exploradas
            int[,] paiLinha = new int[24, 18];  //guarda a linha da casa anterior
            int[,] paiColuna = new int[24, 18]; // guarda coluna da casa anterior

            // 432 pq é o numero de casas do meu mapa 
            int[] filaLinha = new int[432]; // guarda a linha das casas a serem exploradas
            int[] filaColuna = new int[432]; // guarda a coluna das casas a serem exploradas

            int inicioFila = 0; //qual posição sera analizada
            int fimFila = 0; // onde colocar a proxima posição da fila

            // Movimentos possíveis:
            // 0 = direita
            // 1 = esquerda
            // 2 = baixo
            // 3 = cima

            int[] movimentoLinha = { 1, -1, 0, 0 };
            int[] movimentoColuna = { 0, 0, 1, -1 };

            // Limpar as posições visitadas
            for (int i = 0; i < 24; i++)
            {
                for (int j = 0; j < 18; j++)
                {
                    visitado[i, j] = 0;
                }
            }

            // Preparar a fila
            inicioFila = 0;
            fimFila = 0;

            // Colocar a posição do fantasma na fila
            filaLinha[fimFila] = fantasmaLinha;
            filaColuna[fimFila] = fantasmaColuna;
            fimFila++;

            visitado[fantasmaLinha, fantasmaColuna] = 1;

            // se o player tiver com o poder, procura a casa mais distante
            if (temPoder)
            {
                int maiorDistancia = -1;

                int melhorLinha = fantasmaLinha;
                int melhorColuna = fantasmaColuna;

                // Procurar todas as posições possíveis
                while (inicioFila < fimFila)
                {
                    int linhaAtual = filaLinha[inicioFila];
                    int colunaAtual = filaColuna[inicioFila];

                    inicioFila++;

                    // Calcular distância até o jogador
                    int distancia = Math.Abs(linhaAtual - cursorLinha) +
                                    Math.Abs(colunaAtual - cursorColuna);

                    // Verificar se é a posição mais distante
                    if (distancia > maiorDistancia)
                    {
                        maiorDistancia = distancia;

                        melhorLinha = linhaAtual;
                        melhorColuna = colunaAtual;
                    }

                    // Analisar os quatro movimentos possíveis
                    for (int i = 0; i < 4; i++)
                    {
                        int novaLinha = linhaAtual + movimentoLinha[i];
                        int novaColuna = colunaAtual + movimentoColuna[i];

                        if (novaLinha >= 0 && novaLinha < 24 &&
                            novaColuna >= 0 && novaColuna < 18)
                        {
                            if (mapa[novaLinha, novaColuna] != '#' &&
                                visitado[novaLinha, novaColuna] == 0)
                            {
                                visitado[novaLinha, novaColuna] = 1;

                                paiLinha[novaLinha, novaColuna] = linhaAtual;
                                paiColuna[novaLinha, novaColuna] = colunaAtual;

                                filaLinha[fimFila] = novaLinha;
                                filaColuna[fimFila] = novaColuna;
                                fimFila++;
                            }
                        }
                    }
                }

                // Descobrir o próximo passo até a posição mais distante
                int linhaCaminho = melhorLinha;
                int colunaCaminho = melhorColuna;

                if (linhaCaminho != fantasmaLinha ||
                    colunaCaminho != fantasmaColuna)
                {
                    while (paiLinha[linhaCaminho, colunaCaminho] != fantasmaLinha ||
                           paiColuna[linhaCaminho, colunaCaminho] != fantasmaColuna)
                    {
                        int linhaAnterior = paiLinha[linhaCaminho, colunaCaminho];
                        int colunaAnterior = paiColuna[linhaCaminho, colunaCaminho];


                        linhaCaminho = linhaAnterior;
                        colunaCaminho = colunaAnterior;
                    }

                    fantasmaLinha = linhaCaminho;
                    fantasmaColuna = colunaCaminho;
                }

            }

            // procura a menor distancia ate o jogador
            else
            {

                // Procurar o jogador
                while (inicioFila < fimFila)
                {
                    // Pegar a próxima posição da fila
                    int linhaAtual = filaLinha[inicioFila];
                    int colunaAtual = filaColuna[inicioFila];

                    inicioFila++;

                    // O jogador foi encontrado?
                    if (linhaAtual == cursorLinha &&
                        colunaAtual == cursorColuna)
                    {
                        break;
                    }

                    // Analisar os quatro movimentos possíveis
                    for (int i = 0; i < 4; i++)
                    {
                        int novaLinha = linhaAtual + movimentoLinha[i];
                        int novaColuna = colunaAtual + movimentoColuna[i];

                        // Verificar se a posição está dentro do mapa
                        if (novaLinha >= 0 && novaLinha < 24 &&
                            novaColuna >= 0 && novaColuna < 18)
                        {
                            // Verificar se não é parede e se não foi visitada
                            if (mapa[novaLinha, novaColuna] != '#' &&
                                visitado[novaLinha, novaColuna] == 0)
                            {
                                // Marcar como visitada
                                visitado[novaLinha, novaColuna] = 1;

                                // Guardar de onde viemos
                                paiLinha[novaLinha, novaColuna] = linhaAtual;
                                paiColuna[novaLinha, novaColuna] = colunaAtual;

                                // Adicionar a posição à fila
                                filaLinha[fimFila] = novaLinha;
                                filaColuna[fimFila] = novaColuna;
                                fimFila++;
                            }
                        }
                    }
                }

                // Verificar se o jogador foi encontrado
                if (visitado[cursorLinha, cursorColuna] == 1)
                {
                    int linhaCaminho = cursorLinha;
                    int colunaCaminho = cursorColuna;
                    // Voltar pelo caminho até encontrar o próximo passo
                    while (paiLinha[linhaCaminho, colunaCaminho] != fantasmaLinha ||
                           paiColuna[linhaCaminho, colunaCaminho] != fantasmaColuna)
                    {
                        int linhaAnterior = paiLinha[linhaCaminho, colunaCaminho];
                        int colunaAnterior = paiColuna[linhaCaminho, colunaCaminho];

                        linhaCaminho = linhaAnterior;
                        colunaCaminho = colunaAnterior;

                        // Evitar continuar caso não exista um caminho válido
                        if (linhaCaminho < 0 || linhaCaminho >= 24 ||
                            colunaCaminho < 0 || colunaCaminho >= 18)
                        {
                            return;
                        }
                    }

                    // Mover o fantasma um passo em direção ao jogador
                    fantasmaLinha = linhaCaminho;
                    fantasmaColuna = colunaCaminho;
                }
            }
        }

        //verifica se o mapa inteiro foi limpo
        private bool mapaLimpo()
        {
            quadradosLimpos = 0;
            for (int i = 0; i < 24; i++)
            {
                for (int j = 0; j < 18; j++)
                {
                    if (mapa[i, j] == '0')
                    {
                        quadradosLimpos++;
                    }
                }
            }

            if (quadradosLimpos == 215)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void derrota()
        {
            timer1.Enabled = false;
            lblTempo.Text = "GAME OVER";
            btnComecar.Image = iniciar;
            rodando = false;
            timer2.Enabled = false;

        }

        //sorteia a posição dos arquivos, para eles ficarem pulando a cada tick do contador 2 
        private void sortearArquivoPosicao()
        {
            Random random = new Random();

            int numero1 = random.Next(1, 4);
            int numero2 = random.Next(1, 4);
            int numero3 = random.Next(1, 4);
            int numero4 = random.Next(1, 4);

            // Arquivo 1
            if (numero1 == 1)
            {
                arquivo1 = Image.FromFile("../../src/arquivo1-meio.png");
            }
            else if (numero1 == 2)
            {
                arquivo1 = Image.FromFile("../../src/arquivo1-cima.png");
            }
            else
            {
                arquivo1 = Image.FromFile("../../src/arquivo1-baixo.png");
            }

            // Arquivo 2
            if (numero2 == 1)
            {
                arquivo2 = Image.FromFile("../../src/arquivo2-meio.png");
            }
            else if (numero2 == 2)
            {
                arquivo2 = Image.FromFile("../../src/arquivo2-cima.png");
            }
            else
            {
                arquivo2 = Image.FromFile("../../src/arquivo2-baixo.png");
            }

            // Arquivo 3
            if (numero3 == 1)
            {
                arquivo3 = Image.FromFile("../../src/arquivo3-meio.png");
            }
            else if (numero3 == 2)
            {
                arquivo3 = Image.FromFile("../../src/arquivo3-cima.png");
            }
            else
            {
                arquivo3 = Image.FromFile("../../src/arquivo3-baixo.png");
            }

            // Arquivo 4
            if (numero4 == 1)
            {
                arquivo4 = Image.FromFile("../../src/arquivo4-meio.png");
            }
            else if (numero4 == 2)
            {
                arquivo4 = Image.FromFile("../../src/arquivo4-cima.png");
            }
            else
            {
                arquivo4 = Image.FromFile("../../src/arquivo4-baixo.png");
            }
            }


        //a cada tick sorteia uma imagem de arquivo diferente
        private void timer2_Tick(object sender, EventArgs e)
        {
            sortearArquivoPosicao();
            pbxMapa.Invalidate();
        }


        //esse sorteia a distribuição deles pelo mapa, sendo unica a cada novo jogo e fixa dentro de cada partida
        private void sortearArquivos()
        {
            Random random = new Random();

            for (int i = 0; i < 24; i++)
            {
                for (int j = 0; j < 18; j++)
                {
                    if (mapa[i, j] == '1')
                    {
                        int arquivo = random.Next(1, 5);

                        // guarda o número sorteado
                        mapa[i, j] = arquivo.ToString()[0];
                    }
                }
            }
        }
    }

}
