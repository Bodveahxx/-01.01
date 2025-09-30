using NewTech.AuthEvents;
using NewTech.CaptchaUtil;
using NewTech.FormsUtil;
using NewTech.TableEntity;
using System.Windows.Forms;

namespace NewTech
{
    [PooledForm(typeof(AuthForm))]
    public partial class AuthForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private int _countOfFailedAuth = 0;
        private DateTime? _blockTime;
        private Captcha _captcha = new Captcha();

        public AuthForm(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
            InitializeComponent();
            CaptchaPanel.Enabled = false;
            CaptchaPanel.Visible = false;
            Auth auth = new Auth(this);
            LoginButton.Click += auth.Login;
            auth.OnCurrentUserChange += GoToMainForm;
            hideOrShowPasswordCheckBox.CheckedChanged += HideOrShowPassword;
        }

        private void GoToMainForm(User user)
        {
            if (user.HasError)
            {
                _countOfFailedAuth++;
                if (_countOfFailedAuth == 2)
                {
                    _blockTime = DateTime.Now;
                    StartTimer(3 * 60); // 3 минуты блокировка
                }
                else if (_countOfFailedAuth >= 3)
                {
                    LoginButton.Enabled = false;
                    TimeLeftLabel.Text = "Вход заблокирован";
                }
                ErrorLable.Text = user.Error;
                captchaPictureBox.Image = _captcha.CreateImage(captchaPictureBox.Width, captchaPictureBox.Height);
                CaptchaPanel.Enabled = true;
                CaptchaPanel.Visible = true;
                return;
            }

            _countOfFailedAuth = 0;
            _blockTime = null;
            TimeLeftLabel.Text = "";
            MainForm form = (MainForm)FormsPool.Get(typeof(MainForm));
            form.Construct(user);
            form.ShowPool();
            this.ClosePool();
        }

        private void StartTimer(int seconds)
        {
            Timer timer = new Timer { Interval = 1000 };
            timer.Tick += (s, e) =>
            {
                int remaining = (int)(_blockTime.Value.AddMinutes(3) - DateTime.Now).TotalSeconds;
                if (remaining <= 0)
                {
                    timer.Stop();
                    LoginButton.Enabled = true;
                    TimeLeftLabel.Text = "";
                    return;
                }
                var sec = (remaining % 60).ToString().PadLeft(2, '0');
                TimeLeftLabel.Text = $"{remaining / 60}:{sec}";
            };
            timer.Start();
        }

        private void HideOrShowPassword(object sender, EventArgs e)
        {
            PasswordField.PasswordChar = hideOrShowPasswordCheckBox.Checked ? '\0' : '*';
        }

        private void SendButtonClick(object sender, EventArgs e)
        {
            if (_captcha.Check(CaptchaTextBox.Text))
            {
                CaptchaPanel.Enabled = false;
                CaptchaPanel.Visible = false;
                CaptchaTextBox.Text = "";
            }
            else
            {
                ErrorLable.Text = "Капча введена неверно";
                captchaPictureBox.Image = _captcha.CreateImage(captchaPictureBox.Width, captchaPictureBox.Height);
            }
        }

        private void ReGenerateCaptchaButton_Click(object sender, EventArgs e)
        {
            captchaPictureBox.Image = _captcha.CreateImage(captchaPictureBox.Width, captchaPictureBox.Height);
        }

        private void LoginGuestButtonClick(object sender, EventArgs e)
        {
            GoToMainForm(new User { Guest = true });
        }
    }
}