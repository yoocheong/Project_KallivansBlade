public interface IStaminaConsumer
{
    public bool CanConsume();
    public void Consume(float amount);
}
