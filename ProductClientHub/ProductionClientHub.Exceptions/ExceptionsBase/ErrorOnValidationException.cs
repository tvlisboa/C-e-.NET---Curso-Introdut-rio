namespace ProductionClientHub.Exceptions.ExceptionsBase
{
    public class ErrorOnValidationException : ProductClientHubException
    {
        /*
         * criando uma propriedade para armazenar os erros de validação
         */

        private readonly List<string> _erros;
        public ErrorOnValidationException(List<string> errorMessages) : base(string.Empty)
        {
            _erros = errorMessages;
        }

        public override List<string> GetErrors()
        {
            return _erros;
        }
    }
}
