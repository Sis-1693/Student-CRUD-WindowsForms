-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Jul 05, 2026 at 03:43 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `studentdb1`
--

-- --------------------------------------------------------

--
-- Table structure for table `students`
--

CREATE TABLE `students` (
  `id` int(11) NOT NULL,
  `firstname` varchar(50) DEFAULT NULL,
  `lastname` varchar(50) DEFAULT NULL,
  `city` varchar(50) DEFAULT NULL,
  `pincode` varchar(10) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`id`, `firstname`, `lastname`, `city`, `pincode`) VALUES
(1, 'salman', 'shaikh', 'kurla mumbai', '400070'),
(4, 'sadan ', 'shaikh', 'kurla', '400026'),
(5, 'sana ', 'shaikh', 'dadar', '400088'),
(7, 'sachin', 'kumar', 'sion', '400022'),
(9, 'Salman', 'Shaikh', 'mumbai', '400070'),
(13, 'sana ', 'shaikh', 'dadar east', '400088'),
(14, 'sachin kumar', 'yadav', 'mumbai ', '400033'),
(15, 'sana ', 'shaikh', 'dadar', '400014'),
(17, 'salim', 'pathan', 'kurla mumbai', '400070'),
(18, 'sadan ', 'shaikh', 'kurla east', '400024'),
(19, 'sadan ', 'pathan', 'kurla', '400026'),
(20, 'sachin', 'pandit', 'sion', '400022'),
(21, 'salman', 'shaikh', 'kurla', '400026'),
(22, 'sana ', 'pathan', 'dadar east', '400088'),
(23, 'sadan ', 'pathan', 'kurla', '400026'),
(24, 'Salman', 'Shaikh', 'pune', '400070');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `students`
--
ALTER TABLE `students`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=25;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
