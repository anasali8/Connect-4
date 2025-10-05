using Connect_4.App_Classes.GameLogic;
using Connect_4.App_Classes.Models;

namespace Connect_4
{
    public partial class frmStart : Form
    {
        private GameMode gameMode;
        private Player player1;
        private Player player2;
        



        public frmStart()
        {
            InitializeComponent();
        }

        #region FormLoad
        private void frmStart_Load(object sender, EventArgs e)
        {
            grbOnePlayer.Enabled = false;
            grbOnePlayer.Visible = false;

            grbTwoPlayers.Enabled = false;
            grbTwoPlayers.Visible = false;
        }
        #endregion

        #region Functions

        public void StartGame()
        {
            if (gameMode == GameMode.Player_vs_Computer)
            {
                using (var frmGame = new frmGame(GameMode.Player_vs_Computer, player1, player2))
                {
                    this.Hide();
                    frmGame.ShowDialog();
                    this.Show();
                }
            }
            else if (gameMode == GameMode.Player_vs_Player)
            {
                using (var frmGame = new frmGame(GameMode.Player_vs_Player, player1, player2))
                {
                    this.Hide();
                    frmGame.ShowDialog();
                    this.Show();
                }
            }

        }
        #endregion

        #region Events
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPVC_Click(object sender, EventArgs e)
        {
            grbOnePlayer.Enabled = true;
            grbOnePlayer.Visible = true;
            grbTwoPlayers.Enabled = false;
            grbTwoPlayers.Visible = false;
        }

        private void btnPVP_Click(object sender, EventArgs e)
        {
            grbOnePlayer.Enabled = false;
            grbOnePlayer.Visible = false;
            grbTwoPlayers.Enabled = true;
            grbTwoPlayers.Visible = true;

        }
        #endregion


        private void btnStart_PVC_Click(object sender, EventArgs e)
        {
            this.gameMode = GameMode.Player_vs_Computer;
            player1 = new Player(1, txtPlayer.Text.Trim());
            player2 = new Player(2, "Computer");
            StartGame();
        }

        private void btnStart_PVP_Click(object sender, EventArgs e)
        {
            this.gameMode = GameMode.Player_vs_Player;
            player1 = new Player(1, txtPlayer1.Text.Trim());
            player2 = new Player(2, txtPlayer2.Text.Trim());
            StartGame();
        }
    }
}
