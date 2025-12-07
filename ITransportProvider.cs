namespace ConsoleAppLogisticAggregator;

public interface ITransportProvider
{
    (decimal, double) Calculate(double distance, double weight);
}