using QRCoder;
using static QRCoder.PayloadGenerator;

namespace Gerar_QR_Code;

/// <summary>
/// Formulário para o usuário final, onde ele pode gerar um QR Code, utilizando um dos seguintes tipos de conteúdo: Mensagem SMS, Mensagem WhatsApp, Telefone ou URL (Website).
/// </summary>
public partial class Form_Gerar_QR_Code : Form
{
    public Form_Gerar_QR_Code()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Clique no botão 'Gerar o QR Code'.
    /// </summary>
    private void Btn_Gerar_Click(object sender, EventArgs e)
    {
        GerarQRCode();
    }

    /// <summary>
    /// Gerar o QR Code, de acordo com o tipo selecionado.
    /// </summary>
    private void GerarQRCode()
    {
        if (Msk_Conteudo.Text.Trim().Length > 0)
        {
            string payload = string.Empty;

            // Índices
            // 0 - Mensagem SMS
            // 1 - Mensagem WhatsApp
            // 2 - Telefone
            // 3 - URL (Website)
            int selectedIndex = Cmb_Tipo.SelectedIndex;
            if (selectedIndex == 0)
            {
                if (Msk_Conteudo.Text.Trim().Length > 0)
                {
                    SMS generator = new(Msk_Conteudo.Text.Trim());
                    payload = generator.ToString();
                }
                else
                {
                    MessageBox.Show("Digite a mensagem do QR Code", "Atenção",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (selectedIndex == 1)
            {
                if (Msk_Conteudo.Text.Trim().Length > 0)
                {
                    WhatsAppMessage generator = new WhatsAppMessage(Msk_Conteudo.Text.Trim());
                    payload = generator.ToString();
                }
                else 
                { 
                    MessageBox.Show("Digite a mensagem do QR Code", "Atenção",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (selectedIndex == 2)
            {
                string telefoneNumero = Msk_Conteudo.Text.Replace(" ", "")
                    .Replace("-","")
                    .Replace("(","")
                    .Replace(")","");

                if (telefoneNumero.Length > 0)
                {
                    string telefone = $"+55{telefoneNumero}";
                    PhoneNumber generator = new(telefone);
                    payload = generator.ToString();
                }
                else
                {
                    MessageBox.Show("Digite o telefone do QR Code", "Atenção",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (selectedIndex == 3)
            {
                string textoUrl = Msk_Conteudo.Text.Replace("https://", "").Trim();

                if (textoUrl.Length > 0)
                {
                    try
                    {
                        Uri generator = new(Msk_Conteudo.Text.Trim());
                        payload = generator.ToString();
                    }
                    catch {
                        MessageBox.Show("Digite a URL do QR Code", "Atenção",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Digite a URL do QR Code", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Selecione o tipo de conteúdo do QR Code", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Credencioal de autenticação
            //OneTimePassword generator = new OneTimePassword()
            //{
            //    Secret = "Senha123",
            //    Issuer = "Programação Plena",
            //    Label = "diego@fake.io"
            //};

            QRCodeGenerator qRCodeGenerator = new();
            QRCodeData qRCodeData = qRCodeGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            QRCode qRCode = new(qRCodeData);
            Pic_Qrcode.Image = qRCode.GetGraphic(6);
        }
        else
        {
            MessageBox.Show("Digite o conteúdo do QR Code", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>
    /// Clique no botão Prosseguir
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Btn_Prosseguir_Click(object sender, EventArgs e)
    {
        Msk_Conteudo.Text = "";

        // Índices
        // 0 - Mensagem SMS
        // 1 - Mensagem WhatsApp
        // 2 - Telefone
        // 3 - URL (Website)
        int selectedIndex = Cmb_Tipo.SelectedIndex;
        if (selectedIndex == 2)
        {
            Msk_Conteudo.Mask = "(99) 00000-0000";
        }
        else if (selectedIndex == 3)
        {
            Msk_Conteudo.Mask = "https://CCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCC" +
                "CCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCC";
        }
        else
        {
            Msk_Conteudo.Mask = "";
        }

        // Habilitar ou desabilitar os itens na interface
        if (selectedIndex >= 0 && selectedIndex < 4)
        {
            Msk_Conteudo.Enabled = true;
            Btn_Gerar.Enabled = true;
        }
        else
        {
            Msk_Conteudo.Enabled = false;
            Btn_Gerar.Enabled = false;
        }
    }
}
