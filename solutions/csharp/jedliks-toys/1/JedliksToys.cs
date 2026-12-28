class RemoteControlCar
{
    private int _distance = 0;
    private int _batterie = 100;
    
    public static RemoteControlCar Buy()
        => new RemoteControlCar();

    public string DistanceDisplay()
        => $"Driven {_distance} meters";

    public string BatteryDisplay(){
        return (_batterie>0) ? $"Battery at {_batterie}%" : $"Battery empty"; 
    }

    public void Drive()
    {
        if(_batterie>0){
            _batterie -=1;
            _distance += 20;
        }
    }
}
