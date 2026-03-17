using Inlämningsuppgift1Adressbok.Classes;

namespace Inlämningsuppgift1Adressbok
{
    public partial class Adressbok : Form
    {
        // Lista för att lagra adresser
        private List<Adress> addresses = new List<Adress>();
        // Den för närvarande valda adressen
        private Adress selectedAdress = null;
        public Adressbok()
        {
            InitializeComponent();
            // Lambda-uttryck för att hantera Load-händelsen istället för två små metoder
    
            this.Load += (s, e) => 
            {
                addresses = Storage.Load();
                UpdateAdressList();
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Adress adress = new Adress
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Street = txtStreet.Text,
                PostalCode = txtZip.Text,
                City = txtCity.Text,
                PhoneNumber = txtTelephone.Text,
                Email = txtEmail.Text
            };

            // Om en adress är markerad, uppdatera den istället för att lägga till en ny

            if (selectedAdress != null)
            {
                addresses.Remove(selectedAdress);
                selectedAdress = null;
            } 


            else if (new[] { txtFirstName, txtLastName, txtStreet, txtZip, txtCity, txtTelephone, txtEmail }
            .Any(tb => string.IsNullOrWhiteSpace(tb.Text))) //Any returnerar true eller false om någon av textfälten matchar villkoret dvs är tomma
            {
                MessageBox.Show("Vänligen fyll i alla fält.");
                return;
            }

            addresses.Add(adress);
            Storage.Save(addresses);
            UpdateAdressList();
            ClearInputFields();
        }

        //Markerar den valda adressen och fyller i textfälten för uppdatering
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstAdresses.SelectedItem == null)
            {
                MessageBox.Show("Välj en adress att uppdatera.");
                return;
            }

            selectedAdress = (Adress)lstAdresses.SelectedItem;

            txtFirstName.Text = selectedAdress.FirstName;
            txtLastName.Text = selectedAdress.LastName;
            txtStreet.Text = selectedAdress.Street;
            txtZip.Text = selectedAdress.PostalCode;
            txtCity.Text = selectedAdress.City;
            txtTelephone.Text = selectedAdress.PhoneNumber;
            txtEmail.Text = selectedAdress.Email;
        }

        // Raderar den valda adressen från listan och uppdaterar filen
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Kontrollera att en adress är vald
            if (lstAdresses.SelectedItem == null)
            {
                MessageBox.Show("Välj en adress att radera.");
                return;
            }

            Adress adressToDelete = (Adress)lstAdresses.SelectedItem;
            addresses.Remove(adressToDelete);

            Storage.Save(addresses);
            UpdateAdressList();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
                        var results = LinqAdresses();
            lstAdresses.DataSource = results;
        }

        private List<Adress> LinqAdresses()
        {
            //OrdinalIgnoreCase gör att sökningen inte är skiftlägeskänslig

            var query = from adress in addresses
                        where adress.FirstName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                              adress.LastName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                              adress.City.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                              adress.Email.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)
                        select adress;
            return query.ToList();
        }

        // Rensar och uppdaterar listboxen med den aktuella adresslistan
        private void UpdateAdressList()
        {
            lstAdresses.DataSource = null; //Nollställer datakällan för att uppdatera listan
            lstAdresses.DataSource = addresses; //DataSource är en egenskap som används för att binda en lista med objekt till en kontroll
        }

        // Rensar alla inmatningsfält
        private void ClearInputFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtStreet.Clear();
            txtZip.Clear();
            txtCity.Clear();
            txtTelephone.Clear();
            txtEmail.Clear();
        }
    }
}
