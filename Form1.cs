namespace MiniDiceGame
{
    public partial class FrmMiniDiceGame : Form
    {
        public FrmMiniDiceGame()
        {
            InitializeComponent();
        }

        private void StartGame()
        {
            EnemysTurn();
        }

        // Turn of player
        private void PlayersTurn()
        {
            GeneratePlayersDiceOne();
            GeneratePlayersDiceNumTwo();
        }

        // Turn of enemy
        private async void EnemysTurn() // async is used cause we use await
        {
            LblOpponentsTurn.Visible = true;

            await Task.Delay(2000); // Waits for 2 seconds
            GenerateEnemysDiceOne();

            await Task.Delay(2000); // Waits for 2 seconds
            GenerateEnemysDiceTwo();

            await Task.Delay(1000); // waits 1 second before the label is no longer visible
            LblOpponentsTurn.Visible = false;
        }

        // Gets a random dice number (1-6)
        private static int RollDice()
        {
            Random rand = new Random();
            return rand.Next(1, 7);
        }

        // Players dice
        private void GeneratePlayersDiceOne()
        {
            LblPlayerDiceNumOne.Text = RollDice().ToString();
        }

        private void GeneratePlayersDiceNumTwo()
        {
            LblPlayerDiceNumTwo.Text = RollDice().ToString();
        }

        // Enemys dice
        private void GenerateEnemysDiceOne()
        {
            LblOpponentDiceNumOne.Text = RollDice().ToString();
        }

        private void GenerateEnemysDiceTwo()
        {
            LblOpponentDiceNumTwo.Text = RollDice().ToString();
        }


        // Click events
        private void BtnStartGame_Click(object sender, EventArgs e)
        {
            StartGame();
        }
    }
}
