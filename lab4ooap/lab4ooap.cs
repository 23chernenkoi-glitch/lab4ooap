using System;

interface AlarmCImpl
{
    void ring();
    void notifyUser();
}

class PhoneAlarm : AlarmCImpl
{
    public void ring()
    {
        Console.WriteLine("Телефонний будильник дзвонить!");
    }

    public void notifyUser()
    {
        Console.WriteLine("Телефон показує повідомлення.");
    }
}

class SoundAlarm : AlarmCImpl
{
    public void ring()
    {
        Console.WriteLine("Гучний сигнал будильника!");
    }

    public void notifyUser()
    {
        Console.WriteLine("Повідомлення: Час прокидатися!");
    }
}

abstract class AlarmC
{
    protected AlarmCImpl impl;

    public AlarmC(AlarmCImpl impl)
    {
        this.impl = impl;
    }

    public abstract void start();
    public abstract void stop();
    public abstract void toWake();
}

class AlarmClock : AlarmC
{
    public AlarmClock(AlarmCImpl impl) : base(impl) { }

    public override void start()
    {
        Console.WriteLine("Будильник запущено.");
    }

    public override void stop()
    {
        Console.WriteLine("Будильник зупинено.");
    }

    public override void toWake()
    {
        impl.ring();
        impl.notifyUser();
    }
}

class Program
{
    static void Main()
    {
        AlarmC alarm = new AlarmClock(new PhoneAlarm());

        alarm.start();
        alarm.toWake();
        alarm.stop();

        Console.ReadKey();
    }
}
