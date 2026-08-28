namespace Gerar_QR_Code;

/// <summary>
/// Aplicativo desktop, onde o usuário final pode gerar um QR Code, utilizando um dos seguintes tipos de conteúdo: Mensagem SMS, Mensagem WhatsApp, Telefone ou URL (Website).
/// </summary>
internal static class Program
{
    /// <summary>
    ///  Entrada principal do aplicativo.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form_Gerar_QR_Code());
    }
}