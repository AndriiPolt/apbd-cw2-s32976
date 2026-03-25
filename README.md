# Equipment Rental Service

## Opis funkcjonalności

Program umożliwia zarządzanie procesem wypożyczania sprzętu na uczelni.
Obsługa różnych typów sprzętu takich jak Laptop, Aparat i Projektor.
Limity wypożyczeń Student max 2 przedmioty, Employee max 5 przedmiotów.
Uniemożliwia wypożyczenie przedmiotu który jest aktualnie zajęty.
Naliczanie opłaty za zwrot po terminie 15 PLN za dzień.
Wyświetlanie aktualnej listy sprzętu wraz ze statusem dostępności.

### Podział klas i struktura

Kod został podzielony na dwa foldery
Models: Zawiera klasy Equipment, User oraz Employee. Wykorzystanie klas abstrakcyjnych pozwoliło uniknąć powielania kodu wspólne cechy są w klasach bazowych, a szczegóły w klasach pochodnych.
Services: Zawiera klasę RentalManager, która odpowiada za obsługe serwisów takich jak AddUser, Rent, AddEquipment, Return i PrintAllItems.

### Kohezja, Coupling i Odpowiedzialność

Kohezja: Każda klasa ma jedno określone zadanie. Klasy modeli przechowują dane, a RentalManager obsługuje serwisy.
Coupling: Logika RentalManager opiera się na abstrakcyjnej klasie Equipment i User a nie na konkretnych typach. Dzięki temu dodanie nowego typu sprzętu i użytkownika nie wymaga modyfikacji logiki wypożyczania.
Odpowiedzialność: Przykładowo Return odpowiada za zwrot i wyliczenie kary co pozwala na łatwą zmiane wielkości kary w przyszłości
