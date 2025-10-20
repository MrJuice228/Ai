namespace PI_32_1_Demenkov_Ai.NeuroNet
{
    enum MemoryMode //режим работы памяти
    {
        GET, //считывание памяти
        SET, //сохранение
        INIT //инициализация
    }
    enum NeuronType //тип нейрона
    {
        Hidden, //скрытый нейрон
        Output //выходной нейрон
    }

    enum NetworkMode
    {
        Train, //обученние
        Test, //тренировка
        Demo //распознавание
    }
}
