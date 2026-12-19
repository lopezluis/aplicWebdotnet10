# Falla Base de Datos

Cuando ejecutas el comando:

~~~bash
/usr/lib/postgresql/17/bin/psql --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu
~~~

Y te sesponde:

~~~text
psql: error: falló la conexión al servidor en «192.168.0.100», puerto 5432: Conexión rehusada
        ¿Está el servidor en ejecución en ese host y aceptando conexiones TCP/IP?
~~~

Es poque el servicio de base de datos está caído.

## 1. Comprobar si PostgreSQL está funcionando

Primero, en la máquina que tiene la dirección IP 192.168.0.100, ejecutá:

~~~bash
/usr/bin/su root --command="systemctl status postgresql"
~~~

Pese a que la respuesta fue:

~~~text
● postgresql.service - PostgreSQL RDBMS
     Loaded: loaded (/usr/lib/systemd/system/postgresql.service; enabled; preset: enabled)
     Active: active (exited) since Fri 2026-12-11 11:29:14 -03; 8h ago
 Invocation: 2a7f45f915924feeb42f06c2e29aaa8d
    Process: 1379 ExecStart=/bin/true (code=exited, status=0/SUCCESS)
   Main PID: 1379 (code=exited, status=0/SUCCESS)
   Mem peak: 1.7M
        CPU: 6ms
~~~

Vemos que dice en su estado de activación: "active (exited)", no entiendo porque no levanta automáticamente, al acceder con psql. Para solucionar, basta con ejecutar el siguiente comando, como si PostgreSQL no estuviera iniciado:

~~~bash
/usr/bin/su root --command="systemctl start postgresql"
~~~

Para comprobar qué instancias de PostgreSQL están instaladas y su estado:

~~~bash
pg_lsclusters
~~~

Responde:

~~~text
Ver Cluster Port Status Owner    Data directory              Log file
17  main    5432 online postgres /var/lib/postgresql/17/main /var/log/postgresql/postgresql-17-main.log
~~~

Vemos que está la instancia de la versión 17, en el puerto 5432, con estado online.

## 2. Comprobar si PostgreSQL escucha en el puerto 5432

En la misma máquina donde funciona PostgreSQL:

~~~bash
/usr/bin/su root --command="ss -ltnp | grep 5432"
~~~

Si PostgreSQL está escuchando correctamente, obtengo:

~~~text
LISTEN 0      200    192.168.0.100:5432      0.0.0.0:*    users:(("postgres",pid=50309,fd=6))                                                    
~~~

Si aparece únicamente:

~~~text
127.0.0.1:5432
~~~

significa que PostgreSQL solamente acepta conexiones locales. En ese caso, una aplicación que intenta conectarse utilizando 192.168.0.100 no podrá establecer la conexión.

## 3. Configurar PostgreSQL para aceptar conexiones de red

En Debian 13.8, el archivo de configuración de PostgreSQL 17.12 normalmente se encuentra en:

~~~filesystem
/etc/postgresql/17/main/postgresql.conf
~~~

Abrilo:

~~~bash
/usr/bin/su root --command="/usr/bin/vim.tiny /etc/postgresql/17/main/postgresql.conf"
~~~

Buscá el parámetro:

~~~text
#listen_addresses = 'localhost'
~~~

Si la aplicación se conecta desde otra máquina de la red, podés configurarlo así:

~~~text
listen_addresses = '*'
~~~

Esto permite que PostgreSQL escuche en todas las interfaces de red disponibles.

También podés especificar exclusivamente la dirección IP del servidor:

~~~text
listen_addresses = 'localhost,192.168.0.100'
~~~

Esta segunda alternativa limita las interfaces en las que PostgreSQL escucha.

## 4. Configurar pg_hba.conf

Aunque PostgreSQL escuche en la interfaz de red, también hay que autorizar las conexiones de los clientes.

Abrí:

~~~bash
/usr/bin/su root --command="/usr/bin/vim.tiny /etc/postgresql/17/main/pg_hba.conf"
~~~

Agregá una regla como esta:

~~~text
host    all    all    192.168.0.0/24    scram-sha-256
~~~

Esto permite conexiones TCP desde las direcciones de la red 192.168.0.x, utilizando autenticación SCRAM-SHA-256.

Importante: si conocés la IP de la máquina donde se ejecuta ASP.NET Core, es preferible autorizar solamente esa dirección. Por ejemplo:

~~~text
host    all    all    192.168.0.50/32    scram-sha-256
~~~

En este ejemplo, 192.168.0.50 representa la IP del cliente, no la del servidor PostgreSQL.

## 5. Reiniciar PostgreSQL

Después de modificar los archivos de configuración:

~~~bash
/usr/bin/su root --command="systemctl restart postgresql"
~~~

Volvé a comprobar:

~~~bash
/usr/bin/su root --command="ss -ltnp | grep 5432"
~~~

Responde:

~~~text
LISTEN 0      200    192.168.0.100:5432      0.0.0.0:*    users:(("postgres",pid=50309,fd=6))
~~~

## 6. Comprobar la conexión desde la máquina de ASP.NET Core

En la máquina donde ejecutás tu aplicación .NET, probá:

~~~bash
nc -vz 192.168.0.100 5432
~~~

Si la conexión funciona, deberías obtener algo parecido a:

~~~text
Connection to 192.168.0.100 5432 port [tcp/postgresql] succeeded!
~~~

Si continúa apareciendo Connection refused, revisá:

* Que 192.168.0.100 sea realmente la IP del servidor PostgreSQL.
* Que PostgreSQL esté escuchando en esa dirección.
* Que no exista un firewall que rechace las conexiones entrantes al puerto 5432.

## 7. Comprobar la cadena de conexión de .NET

En tu proyecto Comercio.Api, la cadena de conexión se encuentra configurada mediante User Secrets.

Podés consultar su valor con:

~~~bash
dotnet user-secrets list --project backend/Comercio.Api
~~~

La configuración debería tener una estructura similar a esta:

~~~bash
Host=192.168.0.100;
Port=5432;
Database=comercio;
Username=postgres;
Password=********;
~~~

Si PostgreSQL está instalado en la misma máquina que ASP.NET Core, y no necesitás conectarte mediante la interfaz de red, podés utilizar:

~~~bash
Host=localhost;
Port=5432;
Database=comercio;
Username=postgres;
Password=********;
~~~

Para determinar exactamente dónde está el problema

Necesitaría confirmar una cuestión:

¿PostgreSQL 17.12 está instalado en la misma máquina Debian 13.8 donde ejecutás Comercio.Api, o está instalado en otra computadora de tu red local cuya IP es 192.168.0.100?

Esto determina cuál es la configuración correcta que debemos utilizar, especialmente para listen_addresses, pg_hba.conf y la cadena de conexión.
