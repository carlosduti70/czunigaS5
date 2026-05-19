using czunigaS5.Models;

namespace czunigaS5.Views;

public partial class vPersona : ContentPage
{
	public vPersona()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        App.PersonRepo.AddNewPerson(txtName.Text);
        lblStatus.Text = App.PersonRepo.Status;
    }

    private void btnListar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        List<Persona> people = App.PersonRepo.GetAllPersons();
        ListarPesonas.ItemsSource = people;
    }
    private void btnEliminar_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var person = button.CommandParameter as Persona;

        if (person != null)
        {
            lblStatus.Text = "";
            App.PersonRepo.DeletePerson(person);
            lblStatus.Text = App.PersonRepo.Status;
        }
    }

    private void btnActualizar_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var person = button.CommandParameter as Persona;

        if (person != null)
        {
            lblStatus.Text = "";

            // Asignar el nuevo nombre
            person.Name = txtName.Text;

            // Actualizar en SQLite
            App.PersonRepo.UpdatePerson(person);

            lblStatus.Text = App.PersonRepo.Status;

            // Refrescar lista
            ListarPesonas.ItemsSource = App.PersonRepo.GetAllPersons();
        }
    }
}