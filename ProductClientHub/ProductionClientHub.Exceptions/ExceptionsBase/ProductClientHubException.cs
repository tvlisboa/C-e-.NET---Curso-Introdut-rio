namespace ProductionClientHub.Exceptions.ExceptionsBase
{
    /*
     * Possui uma heranca do systemexception
     * virando assim uma exception personalizada
     */

    /*
     * Sendo abstract, não pode ser instanciada diretamente
     * nao permite que alguem crie um new ProductClientHubException
     */

    public abstract class ProductClientHubException : SystemException
    {
        public ProductClientHubException(string errorMessage) : base(errorMessage)
        {
        }
    public abstract List<string> GetErrors();
    }
}
