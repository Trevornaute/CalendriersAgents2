-- Création de la base de données
CREATE DATABASE IF NOT EXISTS DBCalendrierAgent CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE DBCalendrierAgent;

-- Table roles
CREATE TABLE IF NOT EXISTS roles (
  id_role INT NOT NULL AUTO_INCREMENT,
  role_name VARCHAR(45) NOT NULL,
  PRIMARY KEY (id_role)
) ENGINE = InnoDB;

-- Table users
CREATE TABLE IF NOT EXISTS users (
  id_user INT NOT NULL AUTO_INCREMENT,
  first_name VARCHAR(45) NOT NULL,
  last_name VARCHAR(45) NOT NULL,
  user_name VARCHAR(45) NOT NULL,
  email VARCHAR(100),
  password VARCHAR(255) NOT NULL,
  reset_password TINYINT(1) NOT NULL DEFAULT 1,
  id_role INT,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  calendar_access_token VARCHAR(36) NOT NULL,
  fcm_token VARCHAR(512),
  PRIMARY KEY (id_user),
  UNIQUE (calendar_access_token),
  UNIQUE (user_name),
  INDEX fk_users_roles_idx (id_role),
  CONSTRAINT fk_users_roles
    FOREIGN KEY (id_role)
    REFERENCES roles (id_role)
    ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE = InnoDB;

-- Table teams
CREATE TABLE IF NOT EXISTS teams (
  id_team INT NOT NULL AUTO_INCREMENT,
  team_name VARCHAR(45) NOT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (id_team)
) ENGINE = InnoDB;

-- Table user_teams
CREATE TABLE IF NOT EXISTS user_teams (
  id_user_team INT NOT NULL AUTO_INCREMENT,
  id_user INT NOT NULL,
  id_team INT NOT NULL,
  PRIMARY KEY (id_user_team),
  INDEX fk_user_teams_users_idx (id_user),
  INDEX fk_user_teams_teams_idx (id_team),
  CONSTRAINT fk_user_teams_users
    FOREIGN KEY (id_user) REFERENCES users (id_user)
    ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT fk_user_teams_teams
    FOREIGN KEY (id_team) REFERENCES teams (id_team)
    ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB;

-- Table calendars
CREATE TABLE IF NOT EXISTS calendars (
  id_calendar INT NOT NULL AUTO_INCREMENT,
  name VARCHAR(255) NOT NULL,
  description TEXT NOT NULL,
  time_zone VARCHAR(100) NOT NULL DEFAULT 'Europe/Brussels',
  year INT NOT NULL,
  create_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  has_public_holidays TINYINT(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (id_calendar),
  UNIQUE (year)
) ENGINE = InnoDB;

-- Table public_holidays
CREATE TABLE IF NOT EXISTS public_holidays (
  id_public_holiday INT NOT NULL AUTO_INCREMENT,
  holiday_date DATE NOT NULL,
  holiday_name VARCHAR(255) NOT NULL,
  is_week_end TINYINT(1) NOT NULL DEFAULT 0,
  is_working_day TINYINT(1) NOT NULL DEFAULT 0,
  id_calendar INT NOT NULL,
  PRIMARY KEY (id_public_holiday),
  INDEX fk_public_holidays_calendars_idx (id_calendar),
  CONSTRAINT fk_public_holidays_calendars
    FOREIGN KEY (id_calendar) REFERENCES calendars (id_calendar)
    ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB;

-- Table predefined_tasks
CREATE TABLE IF NOT EXISTS predefined_tasks (
  id_predefined_task INT NOT NULL AUTO_INCREMENT,
  title VARCHAR(30) NOT NULL,
  description TEXT,
  start_time TIME NOT NULL,
  end_time TIME NOT NULL,
  duration INT NOT NULL,
  color VARCHAR(20),
  id_team INT NOT NULL,
  PRIMARY KEY (id_predefined_task),
  INDEX fk_predefined_tasks_teams_idx (id_team),
  CONSTRAINT fk_predefined_tasks_teams
    FOREIGN KEY (id_team) REFERENCES teams (id_team)
    ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB;

-- Table event_tasks
CREATE TABLE IF NOT EXISTS event_tasks (
  id_event_task INT NOT NULL AUTO_INCREMENT,
  title VARCHAR(30) NOT NULL,
  description TEXT,
  start_date DATETIME NOT NULL,
  end_date DATETIME NOT NULL,
  duration INT NOT NULL,
  id_user_agent INT,
  id_user_creator INT,
  id_team INT,
  id_calendar INT NOT NULL,
  id_predefined_task INT,
  confirmed TINYINT(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (id_event_task),
  INDEX fk_event_tasks_users_agent_idx (id_user_agent),
  INDEX fk_event_tasks_users_creator_idx (id_user_creator),
  INDEX fk_event_tasks_teams_idx (id_team),
  INDEX fk_event_tasks_calendars_idx (id_calendar),
  INDEX fk_event_tasks_predefined_tasks_idx (id_predefined_task),
  CONSTRAINT fk_event_tasks_calendars
    FOREIGN KEY (id_calendar) REFERENCES calendars (id_calendar)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT fk_event_tasks_teams
    FOREIGN KEY (id_team) REFERENCES teams (id_team)
    ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT fk_event_tasks_users_agent
    FOREIGN KEY (id_user_agent) REFERENCES users (id_user)
    ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT fk_event_tasks_users_creator
    FOREIGN KEY (id_user_creator) REFERENCES users (id_user)
    ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT fk_event_tasks_predefined_tasks
    FOREIGN KEY (id_predefined_task) REFERENCES predefined_tasks (id_predefined_task)
    ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE = InnoDB;

-- Table log_changes
CREATE TABLE IF NOT EXISTS log_changes (
  id_log_change INT NOT NULL AUTO_INCREMENT,
  id_event_task_log INT NOT NULL,
  date_time_change DATETIME NOT NULL,
  title VARCHAR(30) NOT NULL,
  id_user_agent INT NOT NULL,
  id_user_creator INT NOT NULL,
  user_name_creator VARCHAR(45) NOT NULL,
  user_name_agent VARCHAR(45) NOT NULL,
  star_time DATETIME NOT NULL,
  end_time DATETIME NOT NULL,
  id_team INT NOT NULL,
  team_name VARCHAR(45) NOT NULL,
  status_modified TINYINT(1) NOT NULL DEFAULT 0,
  status_deleted TINYINT(1) NOT NULL,
  id_calendar INT NOT NULL,
  PRIMARY KEY (id_log_change)
) ENGINE = InnoDB;

-- Insertion des rôles
INSERT INTO roles (id_role, role_name) 
VALUES 
(1, 'Admin'),
(2, 'Manager'),
(3, 'Agent');

-- Insertion d'un utilisateur
INSERT INTO users (id_user, first_name, last_name, user_name, email, password, reset_password, id_role, is_active, calendar_access_token, fcm_token) 
VALUES 
(1, 'admin', 'admin', 'jabadmin', 'admin@exemple.com', '$2a$11$lskofca8611NexbylZoL2usrb0mha3rHNHNSWlq4Wy2aFVtBJHYJS', 0, 1, 1, '00000000-0000-0000-0000-000000000000', NULL);

-- Insertion d'un groupe (équipe)
INSERT INTO teams (id_team, team_name, is_active) 
VALUES 
(1, 'GroupAdmin', 0);

-- Assignation de l'utilisateur à un groupe
INSERT INTO user_teams (id_user_team, id_user, id_team)
VALUES (1, 1, 1);


-- Insertion d'un calendrier
INSERT INTO calendars (name, description, year, time_zone, create_date, has_public_holidays)
VALUES 
('Calendrier 2025', 'Calendrier avec jours fériés 2025', 2025, 'Europe/Brussels', NOW(), 0);
