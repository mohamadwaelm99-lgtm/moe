using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using SampleWinFormsCrudApp.Data;

namespace SampleWinFormsCrudApp
{
    public partial class MainForm : Form
    {
        private readonly SqlCustomerRepository _repository = new();
        private readonly BindingSource _bindingSource = new();
        private BindingList<Customer> _customers = new();

        public MainForm()
        {
            InitializeComponent();

            dataGridCustomers.AutoGenerateColumns = false;
            _bindingSource.DataSource = _customers;
            dataGridCustomers.DataSource = _bindingSource;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            await RunSafeAsync(async () =>
            {
                var customers = await _repository.GetAllAsync();
                _customers = new BindingList<Customer>(new System.Collections.Generic.List<Customer>(customers));
                _bindingSource.DataSource = _customers;
                UpdateStatus($"Loaded {_customers.Count} customers at {DateTime.Now:T}");
            }, "Loading customers...");
        }

        private async void btnLoad_Click(object sender, EventArgs e) => await LoadCustomersAsync();

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out var fullName, out var email))
            {
                return;
            }

            await RunSafeAsync(async () =>
            {
                var customer = new Customer
                {
                    FullName = fullName,
                    Email = email
                };

                var newId = await _repository.AddAsync(customer);
                customer.Id = newId;
                customer.DateCreated = DateTime.Now;
                _customers.Add(customer);
                dataGridCustomers.ClearSelection();
                UpdateStatus($"Added customer #{newId}");
            }, "Adding customer...");
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedCustomer(out var selected))
            {
                MessageBox.Show("Select a customer to update.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInputs(out var fullName, out var email))
            {
                return;
            }

            await RunSafeAsync(async () =>
            {
                selected.FullName = fullName;
                selected.Email = email;
                var affected = await _repository.UpdateAsync(selected);
                if (affected == 0)
                {
                    throw new InvalidOperationException("No rows were updated. The record may have been changed or deleted by another user.");
                }

                dataGridCustomers.Refresh();
                UpdateStatus($"Updated customer #{selected.Id}");
            }, "Updating customer...");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedCustomer(out var selected))
            {
                MessageBox.Show("Select a customer to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"Delete {selected.FullName}?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            await RunSafeAsync(async () =>
            {
                var affected = await _repository.DeleteAsync(selected.Id);
                if (affected > 0)
                {
                    _customers.Remove(selected);
                    ClearInputs();
                    UpdateStatus($"Deleted customer #{selected.Id}");
                }
                else
                {
                    throw new InvalidOperationException("No rows were deleted. The record may already be removed.");
                }
            }, "Deleting customer...");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridCustomers.ClearSelection();
            ClearInputs();
            UpdateStatus("Cleared selection");
        }

        private void dataGridCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (!TryGetSelectedCustomer(out var selected))
            {
                return;
            }

            txtFullName.Text = selected.FullName;
            txtEmail.Text = selected.Email;
        }

        private bool ValidateInputs(out string fullName, out string email)
        {
            fullName = txtFullName.Text.Trim();
            email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Full name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        private bool TryGetSelectedCustomer(out Customer? customer)
        {
            customer = null;
            if (dataGridCustomers.SelectedRows.Count == 0)
            {
                return false;
            }

            if (dataGridCustomers.SelectedRows[0].DataBoundItem is Customer selected)
            {
                customer = selected;
                return true;
            }

            return false;
        }

        private void ClearInputs()
        {
            txtFullName.Text = string.Empty;
            txtEmail.Text = string.Empty;
        }

        private void UpdateStatus(string message)
        {
            statusLabel.Text = message;
        }

        private async Task RunSafeAsync(Func<Task> action, string busyMessage)
        {
            try
            {
                ToggleControls(false);
                UpdateStatus(busyMessage);
                await action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("An error occurred");
            }
            finally
            {
                ToggleControls(true);
            }
        }

        private void ToggleControls(bool enabled)
        {
            btnLoad.Enabled = enabled;
            btnAdd.Enabled = enabled;
            btnUpdate.Enabled = enabled;
            btnDelete.Enabled = enabled;
            btnClear.Enabled = enabled;
        }
    }
}
