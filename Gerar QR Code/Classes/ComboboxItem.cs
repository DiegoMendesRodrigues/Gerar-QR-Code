namespace Gerar_QR_Code.Classes;

/// <summary>
/// Classe utilizada na gestão dos ítens selecionados no ComboBox.
/// </summary>
internal class ComboboxItem
{
    public required string Text { get; set; }
    public required string Value { get; set; }
    public override string ToString() { return Text; }
}
