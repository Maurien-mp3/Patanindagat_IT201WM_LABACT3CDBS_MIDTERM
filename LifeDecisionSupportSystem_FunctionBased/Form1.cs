using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsEmpty(string input) => string.IsNullOrWhiteSpace(input);

        private bool IsNumeric(string input) => double.TryParse(input, out _);

        private bool ValidateForm()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) ||
                cmbUrgency.SelectedItem == null || cmbRisk.SelectedItem == null ||
                numImportance.Value == 0)
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error");
                return false;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Budget and Cost must be numeric values.", "Validation Error");
                return false;
            }
            return true;
        }

        private string CheckAffordability(double budget, double cost)
        {
            if (cost <= budget * 0.5) return "Affordable";
            if (cost <= budget) return "Critical";
            return "Not Affordable";
        }

        private double ComputePriority(int importance, string urgency)
        {
            double urgencyWeight = (urgency == "High") ? 3.0 : (urgency == "Medium") ? 2.0 : 1.0;
            return importance * urgencyWeight;
        }

        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "Low": return "Safe";
                case "Medium": return "Moderate";
                default: return "High Risk";
            }
        }

        private string GenerateDecision(string affordability, double priority, string risk)
        {
            if (affordability == "Not Affordable") return "Not Recommended";
            if (risk == "High Risk" && priority < 15) return "Delay Decision";
            if (affordability == "Affordable" && priority >= 10) return "Proceed Immediately";
            return "Proceed with Caution";
        }

        private string GenerateExplanation(string decision, string affordability)
        {
            if (decision == "Not Recommended") return "The cost exceeds your budget limits.";
            if (decision == "Proceed Immediately") return "This is a low-impact, high-priority move.";
            return "Consider your risks before moving forward.";
        }

        private void DisplayResult(string affordability, double priority, string risk, string decision, string explanation)
        {
            lblAffordability.Text = "Affordability: " + affordability;
            lblPriority.Text = "Priority Score: " + priority.ToString();
            lblRisk.Text = "Risk Evaluation: " + risk;
            lblDecision.Text = "Final Decision: " + decision;
            lblExplanation.Text = "Explanation: " + explanation;
        }

        private void ResetSystem()
        {
            txtBudget.Clear();
            txtCost.Clear();
            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;
            numImportance.Value = 1;
            lblAffordability.Text = "-";
            lblPriority.Text = "-";
            lblRisk.Text = "-";
            lblDecision.Text = "-";
            lblExplanation.Text = "-";
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                double budget = double.Parse(txtBudget.Text);
                double cost = double.Parse(txtCost.Text);
                int importance = (int)numImportance.Value;
                string urgency = cmbUrgency.SelectedItem.ToString();
                string riskLvl = cmbRisk.SelectedItem.ToString();

                string affordability = CheckAffordability(budget, cost);
                double priorityScore = ComputePriority(importance, urgency);
                string riskStatus = EvaluateRisk(riskLvl);
                string finalDecision = GenerateDecision(affordability, priorityScore, riskStatus);
                string explanation = GenerateExplanation(finalDecision, affordability);

                DisplayResult(affordability, priorityScore, riskStatus, finalDecision, explanation);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetSystem();
        }
    }

}
