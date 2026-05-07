using System;
using System.Collections.Generic;
using System.Linq;

namespace ContaBancaria
{
    public class Cores
    {
        public static void Reset() => Console.ResetColor();
        public static void MenuCor() => Console.ForegroundColor = ConsoleColor.Cyan;
        public static void Erro() => Console.ForegroundColor = ConsoleColor.Red;
    }

    public interface IContaRepository
    {
        void ProcurarPorNumero(int numero);
        void ListarTodas();
        void Cadastrar(Conta conta);
        void Atualizar(Conta conta);
        void Deletar(int numero);
        void Sacar(int numero, float valor);
        void Depositar(int numero, float valor);
        void Transferir(int numeroOrigem, int numeroDestino, float valor);
    }

    public abstract class Conta
    {
        private int numero;
        private int agencia;
        private int tipo;
        private string titular;
        private float saldo;

        public Conta(int numero, int agencia, int tipo, string titular, float saldo)
        {
            this.numero = numero;
            this.agencia = agencia;
            this.tipo = tipo;
            this.titular = titular;
            this.saldo = saldo;
        }

        public int GetNumero() => numero;
        public int GetTipo() => tipo;
        public string GetTitular() => titular;
        public float GetSaldo() => saldo;
        public void SetSaldo(float saldo) => this.saldo = saldo;

        public virtual bool Sacar(float valor)
        {
            if (this.saldo < valor) return false;
            this.saldo -= valor;
            return true;
        }

        public void Depositar(float valor) => this.saldo += valor;

        public virtual void Visualizar()
        {
            string tipoS = (tipo == 1) ? "Conta Corrente" : "Conta Poupança";
            Console.WriteLine($"\nConta: {numero} | Ag: {agencia} | Tipo: {tipoS} | Titular: {titular} | Saldo: {saldo:C}");
        }
    }

    public class ContaCorrente : Conta
    {
        private float limite;
        public ContaCorrente(int numero, int agencia, int tipo, string titular, float saldo, float limite)
            : base(numero, agencia, tipo, titular, saldo) => this.limite = limite;

        public override bool Sacar(float valor)
        {
            if (this.GetSaldo() + limite < valor) return false;
            this.SetSaldo(this.GetSaldo() - valor);
            return true;
        }

        public override void Visualizar()
        {
            base.Visualizar();
            Console.WriteLine($"Limite: {limite:C}");
        }
    }

    public class ContaPoupanca : Conta
    {
        private int aniversario;
        public ContaPoupanca(int numero, int agencia, int tipo, string titular, float saldo, int aniversario)
            : base(numero, agencia, tipo, titular, saldo) => this.aniversario = aniversario;

        public override void Visualizar()
        {
            base.Visualizar();
            Console.WriteLine($"Aniversário: {aniversario}");
        }
    }

    public class ContaController : IContaRepository
    {
        private List<Conta> listaContas = new List<Conta>();
        private int contador = 0;

        private void MostrarErro(string mensagem)
        {
            Cores.Erro();
            Console.WriteLine($"\nErro: {mensagem}");
            Cores.Reset();
        }

        public void ProcurarPorNumero(int numero)
        {
            var conta = BuscarNaCollection(numero);
            if (conta != null) conta.Visualizar();
            else MostrarErro($"A conta não foi encontrada!");
        }

        public void ListarTodas()
        {
            if (listaContas.Count == 0) MostrarErro("Não existem contas cadastradas!");
            foreach (var conta in listaContas) conta.Visualizar();
        }

        public void Cadastrar(Conta conta)
        {
            listaContas.Add(conta);
            Console.WriteLine("\nConta criada com sucesso!");
        }

        public void Atualizar(Conta conta)
        {
            var busca = BuscarNaCollection(conta.GetNumero());
            if (busca != null)
            {
                listaContas[listaContas.IndexOf(busca)] = conta;
                Console.WriteLine("\nConta atualizada!");
            }
            else MostrarErro("Conta não encontrada para atualizar.");
        }

        public void Deletar(int numero)
        {
            var conta = BuscarNaCollection(numero);
            if (conta != null)
            {
                listaContas.Remove(conta);
                Console.WriteLine("\nConta deletada.");
            }
            else MostrarErro("Conta não encontrada para deletar.");
        }

        public void Sacar(int numero, float valor)
        {
            var conta = BuscarNaCollection(numero);
            if (conta == null) MostrarErro("Conta não encontrada.");
            else if (conta.Sacar(valor)) Console.WriteLine("\nSaque efetuado!");
            else MostrarErro("Saldo insuficiente.");
        }

        public void Depositar(int numero, float valor)
        {
            var conta = BuscarNaCollection(numero);
            if (conta != null)
            {
                conta.Depositar(valor);
                Console.WriteLine("\nDepósito efetuado!");
            }
            else MostrarErro("Conta não encontrada.");
        }

        public void Transferir(int nOrigem, int nDestino, float valor)
        {
            var cp1 = BuscarNaCollection(nOrigem);
            var cp2 = BuscarNaCollection(nDestino);

            if (cp1 == null) MostrarErro("Conta de origem não encontrada.");
            else if (cp2 == null) MostrarErro("Conta de destino não encontrada.");
            else if (cp1.Sacar(valor))
            {
                cp2.Depositar(valor);
                Console.WriteLine("\nTransferência concluída!");
            }
            else MostrarErro("Saldo insuficiente na conta de origem.");
        }

        public int GerarNumero() => ++contador;
        public Conta BuscarNaCollection(int n) => listaContas.FirstOrDefault(c => c.GetNumero() == n);
    }

    class Program
    {
        static void Main(string[] args)
        {
            ContaController contas = new ContaController();
            int opcao, num, age, tipo, ani, numD;
            float sal, lim, val;
            string tit;

            while (true)
            {
                Cores.MenuCor();
                Console.WriteLine("\n1-Criar | 2-Listar | 3-Consultar | 4-Atualizar | 5-Deletar | 6-Saque | 7-Depósito | 8-Transf | 9-Sair");
                Cores.Reset();
                Console.Write("Opção: ");
                if (!int.TryParse(Console.ReadLine(), out opcao)) continue;
                if (opcao == 9) break;

                switch (opcao)
                {
                    case 1:
                        Console.Write("Agência: "); age = int.Parse(Console.ReadLine());
                        Console.Write("Titular: "); tit = Console.ReadLine();
                        Console.Write("Saldo: "); sal = float.Parse(Console.ReadLine());
                        Console.Write("Tipo (1-CC / 2-CP): "); tipo = int.Parse(Console.ReadLine());
                        if (tipo == 1)
                        {
                            Console.Write("Limite: "); lim = float.Parse(Console.ReadLine());
                            contas.Cadastrar(new ContaCorrente(contas.GerarNumero(), age, tipo, tit, sal, lim));
                        }
                        else
                        {
                            Console.Write("Aniversário: "); ani = int.Parse(Console.ReadLine());
                            contas.Cadastrar(new ContaPoupanca(contas.GerarNumero(), age, tipo, tit, sal, ani));
                        }
                        break;
                    case 2: contas.ListarTodas(); break;
                    case 3:
                        Console.Write("Número: "); num = int.Parse(Console.ReadLine());
                        contas.ProcurarPorNumero(num);
                        break;
                    case 4:
                        Console.Write("Número da conta a atualizar: "); num = int.Parse(Console.ReadLine());
                        var busca = contas.BuscarNaCollection(num);
                        if (busca != null)
                        {
                            Console.Write("Novo Titular: "); tit = Console.ReadLine();
                            Console.Write("Novo Saldo: "); sal = float.Parse(Console.ReadLine());
                            if (busca.GetTipo() == 1)
                            {
                                Console.Write("Novo Limite: "); lim = float.Parse(Console.ReadLine());
                                contas.Atualizar(new ContaCorrente(num, 1, 1, tit, sal, lim));
                            }
                            else
                            {
                                Console.Write("Novo Aniversário: "); ani = int.Parse(Console.ReadLine());
                                contas.Atualizar(new ContaPoupanca(num, 1, 2, tit, sal, ani));
                            }
                        }
                        else
                        {
                            Cores.Erro();
                            Console.WriteLine("Conta não encontrada!");
                            Cores.Reset();
                        }
                        break;
                    case 5:
                        Console.Write("Número: "); num = int.Parse(Console.ReadLine());
                        contas.Deletar(num);
                        break;
                    case 6:
                        Console.Write("Número: "); num = int.Parse(Console.ReadLine());
                        Console.Write("Valor: "); val = float.Parse(Console.ReadLine());
                        contas.Sacar(num, val);
                        break;
                    case 7:
                        Console.Write("Número: "); num = int.Parse(Console.ReadLine());
                        Console.Write("Valor: "); val = float.Parse(Console.ReadLine());
                        contas.Depositar(num, val);
                        break;
                    case 8:
                        Console.Write("Origem: "); num = int.Parse(Console.ReadLine());
                        Console.Write("Destino: "); numD = int.Parse(Console.ReadLine());
                        Console.Write("Valor: "); val = float.Parse(Console.ReadLine());
                        contas.Transferir(num, numD, val);
                        break;
                    default:
                        Cores.Erro();
                        Console.WriteLine("Opção Inválida!");
                        Cores.Reset();
                        break;
                }
            }
        }
    }
}
