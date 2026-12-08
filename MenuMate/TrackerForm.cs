using MenuMate.Properties;
using System.Media;

namespace MenuMate
{
    public partial class TrackerForm : Form
    {
        private readonly int orderNumber;
        private readonly DataManager dataManager = new DataManager();
        private bool isRunning = false;
        private string prevStatus;
        private bool justLoaded = true;

        public TrackerForm(int orderNumber)
        {
            InitializeComponent();
            this.orderNumber = orderNumber;
            this.Icon = Icon.FromHandle(Properties.Resources.logo.GetHicon());
            Refresh();
            timerTrack.Start();
        }

        public async void Refresh()
        {
            if (isRunning)
            {
                return;
            }

            isRunning = true;
            try
            {
                var orders = await dataManager.LoadOrdersAsync();
                if (orders == null)
                {
                    return;
                }
                else
                {
                    foreach (Order order in orders)
                    {
                        if (order.OrderNumber == orderNumber)
                        {
                            lblReceipt.Text = order.GetReceiptText();
                            lblOrderNum.Text = $"Order {orderNumber}";
                            lblReadyIn.Visible = true;
                            if (order.GetMinutesLeft() <= 0)
                            {
                                lblReadyIn.Text = $"Almost ready...";
                            }
                            else
                            {
                                lblReadyIn.Text = $"Ready in about {order.GetMinutesLeft()} minutes";
                            }
                            lblLastUpdated.Text = $"Last updated {DateTime.Now.ToString("h:mm:ss tt")}";
                            if (order.Status == "Received")
                            {
                                trackerBar.Value = 5;
                                lblStatus.Text = "We got your order!";
                                trackerCircleReceived.State = 1;
                                trackerCirclePreparing.State = 0;
                                trackerCircleReady.State = 0;
                                trackerCirclePickedUp.State = 0;
                                if (justLoaded == true)
                                {
                                    justLoaded = false;
                                }
                            }
                            else if (order.Status == "Preparing")
                            {
                                trackerBar.Value = 25;
                                lblStatus.Text = "Your order's being prepared";
                                trackerCircleReceived.State = 2;
                                trackerCirclePreparing.State = 1;
                                trackerCircleReady.State = 0;
                                trackerCirclePickedUp.State = 0;
                                prevStatus = order.Status;
                                if (justLoaded == true)
                                {
                                    justLoaded = false;
                                }
                            }
                            else if (order.Status == "Ready")
                            {
                                trackerBar.Value = 75;
                                lblStatus.Text = "Your order is ready, please pick it up.";
                                lblReadyIn.Visible = false;
                                trackerCircleReceived.State = 2;
                                trackerCirclePreparing.State = 2;
                                trackerCircleReady.State = 1;
                                trackerCirclePickedUp.State = 0;
                                if (prevStatus != "Ready" && justLoaded == false)
                                {
                                    new System.Media.SoundPlayer(Resources.ready).Play();
                                    timerTrack.Stop();
                                    DialogResult result = MessageBox.Show($"Your order, #{orderNumber}", "Your order's ready!", MessageBoxButtons.OK);
                                    if (result == DialogResult.OK)
                                    {
                                        timerTrack.Start();
                                    }
                                }
                                else if (prevStatus != "Ready")
                                {
                                    new System.Media.SoundPlayer(Resources.ready).Play();
                                    timerTrack.Stop();
                                    DialogResult result = MessageBox.Show($"Your order, #{orderNumber}", "Your order's ready!", MessageBoxButtons.OK);
                                    if (result == DialogResult.OK)
                                    {
                                        timerTrack.Start();
                                    }
                                }
                                if (justLoaded == true)
                                {
                                    justLoaded = false;
                                }
                                prevStatus = order.Status;
                               
                            }
                            else
                            {
                                trackerBar.Value = 100;
                                lblStatus.Text = "Enjoy your meal!";
                                lblReadyIn.Visible = false;
                                trackerCircleReceived.State = 2;
                                trackerCirclePreparing.State = 2;
                                trackerCircleReady.State = 2;
                                trackerCirclePickedUp.State = 2;
                                timerTrack.Stop();
                            }
                            return;
                        }
                    }
                    lblReadyIn.Text = "Order not found";
                    return;
                }
            }
            finally
            {
                isRunning = false;
            }
        }

        private void timerTrack_Tick(object sender, EventArgs e)
        {
            Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TrackerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerTrack.Stop();
        }
    }
}
