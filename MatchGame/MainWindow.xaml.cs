using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MatchGame
{
    using System.Windows.Threading;
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        int tenthsOfsecondsElapsed; // 已经过去多少时间
        int matchesFound=0; //玩家已经找到了多少对动物


        public MainWindow()
        {
            InitializeComponent();

            timer.Interval = TimeSpan.FromSeconds(.1);//多长时间滴答一次
            timer.Tick += Timer_Tick;

            SetUpGame();
        }

    

        private void T(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void SetUpGame()
        {
            List<string> animalEoji = new List<string>()
            {
                "🍟","🍟",
                "🍔","🍔",
                "🌭","🌭",
                "🥖","🥖",
                "🧀","🧀",
                "🍳","🍳",
                "🍗","🍗",
                "🍿","🍿",
            };
            Random random = new Random();//创建一个新的随机数生成器
            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {if (textBlock.Name != "timeTextBlock")
                {
                    textBlock.Visibility = Visibility.Visible;
                    int index = random.Next(animalEoji.Count);
                    string nextEmoji = animalEoji[index];   

                    textBlock.Text = nextEmoji;
                    animalEoji.RemoveAt(index);
                }
 
            }
           timer.Start();
            tenthsOfsecondsElapsed = 0;
            matchesFound = 0;// 启动计时器
        }
        TextBlock lastTextBlockclicked;
        bool findingMatch = false;//这会跟踪玩家是否只点击了一对动物中的第一个，现在正在寻找与它配对的动物
        
        
        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)//封装的方法
        {//这个里面有问题
            TextBlock textBlock = sender as TextBlock;
            if (findingMatch == false)
            {// Hidden 可用于隐藏   visible用于再次可见
                textBlock.Visibility = Visibility.Hidden;
                lastTextBlockclicked = textBlock;
                findingMatch = true;
            }
            else if (textBlock.Text == lastTextBlockclicked.Text)
            {
                textBlock.Visibility = Visibility.Hidden;
                findingMatch = false;
                matchesFound++;
                textBlock.Visibility = Visibility.Hidden;
                findingMatch = false;
            }

            else
            {
                lastTextBlockclicked.Visibility = Visibility.Visible;
                findingMatch = false;
            }

        }


        public void TimeTextBlock_MouseDown(object sender, MouseEventArgs e)
        {

            if (matchesFound == 8)
            {
                SetUpGame();//八对动物都找到则重置游戏
            }
         
          
        }  
        public void Timer_Tick(object sender, EventArgs e)
        {
            tenthsOfsecondsElapsed++;
            timeTextBlock.Text = (tenthsOfsecondsElapsed / 10F). ToString("0.0s");
            if (matchesFound == 8)
            {
                timer.Stop();
                timeTextBlock.Text = timeTextBlock.Text + "-play again";
            }
        }
    }
}