namespace DolceStar.Infrastructure.Services
{
    public class DolceFramesService
    {
        public Image GetDolceImg(string img)
        {
            byte[] imageBytes = Convert.FromBase64String(img);
            MemoryStream ms = new MemoryStream(imageBytes);

            Image image = Image.FromStream(ms, true, true);
            return image;
        }

        public DataGridView DolceGridView(DataGridView dgvFormat)
        {
            dgvFormat.EnableHeadersVisualStyles = false;
            dgvFormat.BackgroundColor = Color.Beige;
            dgvFormat.GridColor = Color.Black;
            dgvFormat.AllowUserToAddRows = false;
            dgvFormat.AllowUserToDeleteRows = false;

            //-- Rows format --//
            dgvFormat.RowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.PowderBlue,
                ForeColor = Color.Black,
                Font = new Font("Bodoni MT", 15.75F, FontStyle.Regular, GraphicsUnit.Point),
                SelectionBackColor = Color.Gold,
                SelectionForeColor = Color.Black

            };
            dgvFormat.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.DeepSkyBlue,
                ForeColor = Color.Black,
                Font = new Font("Bodoni MT", 15.75F, FontStyle.Regular, GraphicsUnit.Point),
                SelectionBackColor = Color.Gold,
                SelectionForeColor = Color.Black
            };

            //-- Headers format --//
            dgvFormat.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.Lime,
                ForeColor = Color.Black,
                Font = new Font("Bodoni MT", 15.75F, FontStyle.Bold, GraphicsUnit.Point),
                SelectionBackColor = Color.Lime,
                SelectionForeColor = Color.Black
            };
            dgvFormat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvFormat.RowHeadersVisible = false;
            dgvFormat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFormat.MultiSelect = false;
            return dgvFormat;
        }
    }
}
