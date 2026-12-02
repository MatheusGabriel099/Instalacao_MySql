-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 02/12/2026 às 01:15
-- Versão do servidor: 10.4.28-MariaDB
-- Versão do PHP: 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `bd_dados`
--

-- --------------------------------------------------------

--
-- Estrutura para tabela `tb_socios`
--

CREATE TABLE `tb_socios` (
  `id_Socio` int(11) NOT NULL,
  `Nome_Socio` varchar(50) NOT NULL,
  `Rg` varchar(12) NOT NULL,
  `CPF` varchar(14) NOT NULL,
  `Endereco` varchar(100) NOT NULL,
  `Bairro` varchar(100) NOT NULL,
  `Cep` varchar(9) NOT NULL,
  `Email` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `tb_socios`
--

INSERT INTO `tb_socios` (`id_Socio`, `Nome_Socio`, `Rg`, `CPF`, `Endereco`, `Bairro`, `Cep`, `Email`) VALUES
(1, 'Kaio Luciano Crispim', '12.345.678-9', '157.171.442.71', 'Rua das Acácias Douradas, 482', 'Vila das Águas Claras', '01984-720', 'KaioLuciano.legal@gmail.com.br'),
(2, 'Solange Cristina Fernandes da Silva', '33.433.884-0', '855.714.180-79', 'Rua Águia Alpha, 155', 'Vila das Águias', '09999-999', 'SolangeCristina100@gmail.com');

--
-- Índices para tabelas despejadas
--

--
-- Índices de tabela `tb_socios`
--
ALTER TABLE `tb_socios`
  ADD PRIMARY KEY (`id_Socio`),
  ADD UNIQUE KEY `Rg` (`Rg`),
  ADD UNIQUE KEY `CPF` (`CPF`);

--
-- AUTO_INCREMENT para tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `tb_socios`
--
ALTER TABLE `tb_socios`
  MODIFY `id_Socio` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
