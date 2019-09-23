
## Intercambio Direto - Projeto backend

<br>

### Especificação Backend

<br>

Metodologia:

* Estruturação em camadas;
* Injeção de dependências;
* Domínio rico;
* Camada de IoC (Inversion of control);
* Interfaces;
* Seed;
* Testes;
<br>
Tecnologia:

* .Net Core 2.2;
* Swagger;
* Entity framework core sql;
* Migration design;
* AutoMapper;
* Faker;
<br><br>
### Run project

1. Clonar projeto
#### `git clone https://github.com/Helison/IntercambioDiretoBackend.git`

2. No projeto, botão direto selecionar _Restore NuGet Packages_

3. Executar _Biuld Solution_

4. Criar o banco SQL com o nome __IntercambioDireto__

5. Adicionar __StringConnection__ no appSettings

![settings](https://github.com/Helison/IntercambioDiretoBackend/blob/master/StringConfig.PNG)

6. No _Package Manager Console_ seleciona o projeto default _Eng.Id.Challenge.Net.Domain.Persistence_ e rodar comando
#### `Update-Database`

7. _Start_

8. Utilizar _Swagger_ para visão dos __endpoints__


![Swagger](https://github.com/Helison/IntercambioDiretoBackend/blob/master/Swagger.png)
