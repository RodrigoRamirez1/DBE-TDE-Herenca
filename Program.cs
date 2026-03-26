PessoaFisica pessoaFisica = new PessoaFisica();
pessoaFisica.nome = "Fulano";
pessoaFisica.endereco = "Teste";
pessoaFisica.cpf = "1111111111";

PessoaJuridica pessoaJuridica = new PessoaJuridica();
pessoaJuridica.nome = "ULBRA";
pessoaJuridica.endereco = "Torres/RS";
pessoaJuridica.cnpj = "00000122222/0001";

Conta conta = new Conta();
conta.AbrirConta(pessoaFisica);
conta.AbrirConta(pessoaJuridica);