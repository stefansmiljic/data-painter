namespace DataPainter;

public partial class Form1 : Form
{
    private PictureBox _pictureBox;

    private Bitmap _loadedBitmap;
    private Bitmap _encodedBitmap;

    public void LoadImage()
    {
        OpenFileDialog fileDialog = new OpenFileDialog
        {
            Filter = "Image files (*.png, *.bmp) | *.png; *.bmp"
        };

        if (fileDialog.ShowDialog() != DialogResult.OK)
            return;

        _loadedBitmap?.Dispose();
        _loadedBitmap = new Bitmap(fileDialog.FileName);

        
        _pictureBox.Image = _loadedBitmap;
    }

    public void SaveEncodedImage()
    {
        if (_encodedBitmap == null)
            return;

        using SaveFileDialog saveDialog = new SaveFileDialog
        {
            Filter = "PNG Image (*.png)|*.png|Bitmap Image (*.bmp)|*.bmp"
        };

        if(saveDialog.ShowDialog() != DialogResult.OK ) return;

        _encodedBitmap.Save( saveDialog.FileName );
    }

    public Form1()
    {
        InitializeComponent();

        Panel panel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
        };

        _pictureBox = new PictureBox
        {
            SizeMode = PictureBoxSizeMode.AutoSize,
        };

        panel.Controls.Add(_pictureBox);
        this.Controls.Add(panel);
    }

    private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
    {
        LoadImage();
    }
}