namespace DataPainter;

public partial class Form1 : Form
{

    public void LoadImage()
    {
        //TODO prebaciti u bitman, igrati se sa bitmap, vratiti u image
        OpenFileDialog fileDialog = new OpenFileDialog();
        fileDialog.Filter = "Image files (*.png, *.bmp) | *.png; *.bmp";

        if (fileDialog.ShowDialog() != DialogResult.OK)
            return;

        var image = Image.FromFile(fileDialog.FileName);

        PictureBox pictureBox = new PictureBox();

        pictureBox.Name = "PictureBox";
        pictureBox.Image = image;
        pictureBox.BringToFront();
        pictureBox.Location =  new Point(10,10);
        pictureBox.Size = new Size(image.Width,image.Height);
        pictureBox.Visible = true;

        this.Size = new System.Drawing.Size(image.Width+50,image.Height+100);
        this.Controls.Add(pictureBox);
    }
    public Form1()
    {
        InitializeComponent();
    }

    private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
    {
        LoadImage();
    }
}