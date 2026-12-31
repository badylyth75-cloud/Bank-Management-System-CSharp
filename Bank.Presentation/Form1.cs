namespace Bank.Presentation;
using Bank.Domain.Entities;
using Bank.Infrastructure.Data;
using Bank.Infrastructure.Repositories;
public partial class Form1 : Form
{

    private DbConnectionFactory _connectionFactory;

    private PersonRepository _personRepository;

    private ClientRepository _clientRepository;

    public Form1()
    {
        InitializeComponent();

        _connectionFactory = new DbConnectionFactory();

        _personRepository = new PersonRepository(_connectionFactory);

        _clientRepository = new ClientRepository(_connectionFactory);
    }

    private void txtPersonID_TextChanged(object sender, EventArgs e)
    {

    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }


    private async void btnAddClient_Click_1(object sender, EventArgs e)
    {
        try
        {
            Person person = new Person
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            int personId = await _personRepository.AddAsync(person);

            Client client = new Client
            {
                PersonID = personId,
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                DeletedAt = null
            };

            int clientId = await _clientRepository.AddAsync(client);

            MessageBox.Show(
                $" „  ≈÷«›… «·‘Œ’ Ê«·⁄„Ì· »‰Ã«Õ.\n—ﬁ„ «·‘Œ’: {personId}\n—ﬁ„ «·⁄„Ì·: {clientId}",
                "‰Ã«Õ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "ÕœÀ Œÿ√ √À‰«¡ «·≈÷«›…:\n" + ex.Message,
                "Œÿ√",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private async void btnGetClient_Click(object sender, EventArgs e)
    {

        try
        {
            if (!int.TryParse(txtClientID.Text, out int clientId))
            {
                MessageBox.Show("√œŒ· —ﬁ„ ⁄„Ì· ’ÕÌÕ.");
                return;
            }

            Client? client = await _clientRepository.GetByIdAsync(clientId);

            if (client == null)
            {
                MessageBox.Show("«·⁄„Ì· €Ì— „ÊÃÊœ.");
                return;
            }

            MessageBox.Show(
                $"—ﬁ„ «·⁄„Ì·: {client.ClientID}\n" +
                $"—ﬁ„ «·‘Œ’: {client.PersonID}\n" +
                $"«·«”„ «·√Ê·: {client.Person.FirstName}\n" +
                $"«·«”„ «·√ŒÌ—: {client.Person.LastName}\n" +
                $"«·Â« ›: {client.Person.Phone}\n" +
                $"«·»—Ìœ «·≈·ﬂ —Ê‰Ì: {client.Person.Email}"
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show("ÕœÀ Œÿ√:\n" + ex.Message);
        }
    }

    private void dgvClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }

    private async void btnGetAll_Click(object sender, EventArgs e)
    {

        try
        {
            var clients = await _clientRepository.GetAllAsync();

            dgvClients.DataSource = clients.Select(client => new
            {
                ClientID = client.ClientID,
                PersonID = client.PersonID,
                FirstName = client.Person.FirstName,
                LastName = client.Person.LastName,
                Phone = client.Person.Phone,
                Email = client.Person.Email,
                IsDeleted = client.IsDeleted,
                CreatedAt = client.CreatedAt,
                DeletedAt = client.DeletedAt
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show("ÕœÀ Œÿ√:\n" + ex.Message);
        }
    }
}
