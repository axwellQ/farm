--
-- PostgreSQL database dump
--

-- Dumped from database version 15.5
-- Dumped by pg_dump version 15.5

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: gender; Type: TYPE; Schema: public; Owner: postgres
--

CREATE TYPE public.gender AS ENUM (
    'самец',
    'самка'
);


ALTER TYPE public.gender OWNER TO postgres;

--
-- Name: log_changes(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.log_changes() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    -- Если операция INSERT
    IF TG_OP = 'INSERT' THEN
        INSERT INTO history (table_name, operation_type, record_id, change_date, change_description)
        VALUES (
            TG_TABLE_NAME,
            TG_OP,
            NEW.id,
            NOW(),
            'Добавлен новый клиент: ' || NEW.name
        );
    -- Если операция UPDATE
    ELSIF TG_OP = 'UPDATE' THEN
        INSERT INTO history (table_name, operation_type, record_id, change_date, change_description)
        VALUES (
            TG_TABLE_NAME,
            TG_OP,
            NEW.id,
            NOW(),
            'Изменён клиент: ' || OLD.name || ' -> ' || NEW.name
        );
    -- Если операция DELETE
    ELSIF TG_OP = 'DELETE' THEN
        INSERT INTO history (table_name, operation_type, record_id, change_date, change_description)
        VALUES (
            TG_TABLE_NAME,
            TG_OP,
            OLD.id,
            NOW(),
            'Удалён клиент: ' || OLD.name
        );
    END IF;
    RETURN NULL;
END;
$$;


ALTER FUNCTION public.log_changes() OWNER TO postgres;

--
-- Name: set_created_timestamp(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.set_created_timestamp() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    NEW.created_at := CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$;


ALTER FUNCTION public.set_created_timestamp() OWNER TO postgres;

--
-- Name: animals_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.animals_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.animals_id_seq OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: animals; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.animals (
    id integer DEFAULT nextval('public.animals_id_seq'::regclass) NOT NULL,
    chip_id integer NOT NULL,
    animal_type character varying(50) NOT NULL,
    age integer NOT NULL,
    gender public.gender,
    breed character varying(100),
    color character varying(50),
    health_status text,
    date_chipped date NOT NULL,
    notes text
);


ALTER TABLE public.animals OWNER TO postgres;

--
-- Name: animals_chip_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.animals_chip_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.animals_chip_id_seq OWNER TO postgres;

--
-- Name: animals_chip_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.animals_chip_id_seq OWNED BY public.animals.chip_id;


--
-- Name: clients; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.clients (
    id integer NOT NULL,
    company_name character varying(100),
    type character varying(50),
    contact_phone character varying(20),
    email character varying(100)
);


ALTER TABLE public.clients OWNER TO postgres;

--
-- Name: clients_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.clients_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.clients_id_seq OWNER TO postgres;

--
-- Name: clients_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.clients_id_seq OWNED BY public.clients.id;


--
-- Name: clients_suppliers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.clients_suppliers (
    id integer NOT NULL,
    company_name character varying(100),
    type character varying(50),
    contact_phone character varying(20),
    email character varying(100),
    services text,
    products text
);


ALTER TABLE public.clients_suppliers OWNER TO postgres;

--
-- Name: clients_suppliers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.clients_suppliers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.clients_suppliers_id_seq OWNER TO postgres;

--
-- Name: clients_suppliers_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.clients_suppliers_id_seq OWNED BY public.clients_suppliers.id;


--
-- Name: crops; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.crops (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    area numeric(10,2) NOT NULL,
    yield numeric(10,2),
    planting_date date NOT NULL,
    harvest_date date,
    growth_stage character varying(50),
    notes text,
    seeds_or_fertilizers text
);


ALTER TABLE public.crops OWNER TO postgres;

--
-- Name: crops_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.crops_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.crops_id_seq OWNER TO postgres;

--
-- Name: crops_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.crops_id_seq OWNED BY public.crops.id;


--
-- Name: diagnosis_and_treatment; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.diagnosis_and_treatment (
    id integer NOT NULL,
    animal_id integer,
    diagnosis_date date,
    diagnosis text,
    treatment text,
    notes text
);


ALTER TABLE public.diagnosis_and_treatment OWNER TO postgres;

--
-- Name: diagnosis_and_treatment_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.diagnosis_and_treatment_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.diagnosis_and_treatment_id_seq OWNER TO postgres;

--
-- Name: diagnosis_and_treatment_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.diagnosis_and_treatment_id_seq OWNED BY public.diagnosis_and_treatment.id;


--
-- Name: examinations; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.examinations (
    id integer NOT NULL,
    animal_id integer,
    examination_date date,
    result text,
    notes text
);


ALTER TABLE public.examinations OWNER TO postgres;

--
-- Name: examinations_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.examinations_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.examinations_id_seq OWNER TO postgres;

--
-- Name: examinations_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.examinations_id_seq OWNED BY public.examinations.id;


--
-- Name: finances; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.finances (
    id integer NOT NULL,
    date date,
    income double precision,
    expense double precision
);


ALTER TABLE public.finances OWNER TO postgres;

--
-- Name: finances_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.finances_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.finances_id_seq OWNER TO postgres;

--
-- Name: finances_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.finances_id_seq OWNED BY public.finances.id;


--
-- Name: growth_and_development; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.growth_and_development (
    id integer NOT NULL,
    crop_id integer,
    growth_stage character varying(50),
    check_date date,
    notes text
);


ALTER TABLE public.growth_and_development OWNER TO postgres;

--
-- Name: growth_and_development_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.growth_and_development_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.growth_and_development_id_seq OWNER TO postgres;

--
-- Name: growth_and_development_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.growth_and_development_id_seq OWNED BY public.growth_and_development.id;


--
-- Name: history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.history (
    id integer NOT NULL,
    clients_id integer NOT NULL,
    change_time timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
    change_description text NOT NULL
);


ALTER TABLE public.history OWNER TO postgres;

--
-- Name: history_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.history_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.history_id_seq OWNER TO postgres;

--
-- Name: history_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.history_id_seq OWNED BY public.history.id;


--
-- Name: orderss; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.orderss (
    id integer NOT NULL,
    crop_id integer NOT NULL,
    order_date date NOT NULL,
    quantity numeric(10,2) NOT NULL,
    customer_name character varying(255) NOT NULL,
    delivery_date date,
    status character varying(50) DEFAULT 'Ожидает'::character varying,
    notes text
);


ALTER TABLE public.orderss OWNER TO postgres;

--
-- Name: orderss_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.orderss_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.orderss_id_seq OWNER TO postgres;

--
-- Name: orderss_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.orderss_id_seq OWNED BY public.orderss.id;


--
-- Name: seeds_and_fertilizers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.seeds_and_fertilizers (
    id integer NOT NULL,
    name character varying(100),
    type character varying(50),
    quantity numeric(10,2),
    delivery_date date,
    notes text
);


ALTER TABLE public.seeds_and_fertilizers OWNER TO postgres;

--
-- Name: seeds_and_fertilizers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.seeds_and_fertilizers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.seeds_and_fertilizers_id_seq OWNER TO postgres;

--
-- Name: seeds_and_fertilizers_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.seeds_and_fertilizers_id_seq OWNED BY public.seeds_and_fertilizers.id;


--
-- Name: suppliers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.suppliers (
    id integer NOT NULL,
    company_name character varying(100),
    contact_name character varying(100),
    contact_phone character varying(20),
    email character varying(100),
    address character varying(255)
);


ALTER TABLE public.suppliers OWNER TO postgres;

--
-- Name: suppliers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.suppliers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.suppliers_id_seq OWNER TO postgres;

--
-- Name: suppliers_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.suppliers_id_seq OWNED BY public.suppliers.id;


--
-- Name: userr; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.userr (
    id integer NOT NULL,
    username text NOT NULL,
    password_hash text NOT NULL,
    role text NOT NULL
);


ALTER TABLE public.userr OWNER TO postgres;

--
-- Name: userr_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.userr_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.userr_id_seq OWNER TO postgres;

--
-- Name: userr_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.userr_id_seq OWNED BY public.userr.id;


--
-- Name: users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.users (
    id integer NOT NULL,
    username character varying(50) NOT NULL,
    password character varying(255) NOT NULL,
    role character varying(50) NOT NULL
);


ALTER TABLE public.users OWNER TO postgres;

--
-- Name: users_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.users_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.users_id_seq OWNER TO postgres;

--
-- Name: users_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.users_id_seq OWNED BY public.users.id;


--
-- Name: workers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.workers (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    "position" character varying(100) NOT NULL,
    age integer NOT NULL,
    salary numeric(10,2) NOT NULL,
    taskdescription character varying(255),
    taskdate date NOT NULL,
    workamount integer NOT NULL
);


ALTER TABLE public.workers OWNER TO postgres;

--
-- Name: workers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.workers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.workers_id_seq OWNER TO postgres;

--
-- Name: workers_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.workers_id_seq OWNED BY public.workers.id;


--
-- Name: workerstasks; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.workerstasks (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    "position" character varying(100) NOT NULL,
    age integer NOT NULL,
    salary numeric(10,2) NOT NULL,
    taskdescription character varying(255),
    taskdate date NOT NULL,
    workamount integer NOT NULL
);


ALTER TABLE public.workerstasks OWNER TO postgres;

--
-- Name: workerstasks_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.workerstasks_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.workerstasks_id_seq OWNER TO postgres;

--
-- Name: workerstasks_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.workerstasks_id_seq OWNED BY public.workerstasks.id;


--
-- Name: animals chip_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.animals ALTER COLUMN chip_id SET DEFAULT nextval('public.animals_chip_id_seq'::regclass);


--
-- Name: clients id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.clients ALTER COLUMN id SET DEFAULT nextval('public.clients_id_seq'::regclass);


--
-- Name: clients_suppliers id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.clients_suppliers ALTER COLUMN id SET DEFAULT nextval('public.clients_suppliers_id_seq'::regclass);


--
-- Name: crops id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.crops ALTER COLUMN id SET DEFAULT nextval('public.crops_id_seq'::regclass);


--
-- Name: diagnosis_and_treatment id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.diagnosis_and_treatment ALTER COLUMN id SET DEFAULT nextval('public.diagnosis_and_treatment_id_seq'::regclass);


--
-- Name: examinations id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.examinations ALTER COLUMN id SET DEFAULT nextval('public.examinations_id_seq'::regclass);


--
-- Name: finances id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.finances ALTER COLUMN id SET DEFAULT nextval('public.finances_id_seq'::regclass);


--
-- Name: growth_and_development id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.growth_and_development ALTER COLUMN id SET DEFAULT nextval('public.growth_and_development_id_seq'::regclass);


--
-- Name: history id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.history ALTER COLUMN id SET DEFAULT nextval('public.history_id_seq'::regclass);


--
-- Name: orderss id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.orderss ALTER COLUMN id SET DEFAULT nextval('public.orderss_id_seq'::regclass);


--
-- Name: seeds_and_fertilizers id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.seeds_and_fertilizers ALTER COLUMN id SET DEFAULT nextval('public.seeds_and_fertilizers_id_seq'::regclass);


--
-- Name: suppliers id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.suppliers ALTER COLUMN id SET DEFAULT nextval('public.suppliers_id_seq'::regclass);


--
-- Name: userr id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.userr ALTER COLUMN id SET DEFAULT nextval('public.userr_id_seq'::regclass);


--
-- Name: users id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users ALTER COLUMN id SET DEFAULT nextval('public.users_id_seq'::regclass);


--
-- Name: workers id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.workers ALTER COLUMN id SET DEFAULT nextval('public.workers_id_seq'::regclass);


--
-- Name: workerstasks id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.workerstasks ALTER COLUMN id SET DEFAULT nextval('public.workerstasks_id_seq'::regclass);


--
-- Data for Name: animals; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.animals (id, chip_id, animal_type, age, gender, breed, color, health_status, date_chipped, notes) FROM stdin;
11	2001	Овца	2	самка	Романовская	Белый	Здорова	2023-01-20	Молодая, используется для шерсти
19	2009	Овца	2	самка	Романовская	Белый	Здорова	2023-09-05	Молодая овца
34	4004	Курица	2	самка	Кохинхин	Желтый	Здорова	2023-04-20	Начинающая несушка
37	4007	Курица	2	самка	Плимутрок	Коричневый	Здорова	2023-07-15	Молодая курица
7	1007	Корова	2	самец	Голштинская	Черно-белый	Здорова	2023-07-01	Молодой бык
1	1001	Корова	4	самка	Голштинская	Черно-белый	Здорова	2020-01-10	Молочная порода
2	1002	Корова	3	самка	Джерсейская	Коричневый	Здорова	2022-02-15	Молодая и активная
3	1003	Корова	4	самка	Голштинская	Черно-белый	Проблемы с суставами	2021-03-20	Пожилая, требуется наблюдение
4	1004	Корова	3	самец	Симентальская	Рыжий	Здорова	2022-04-10	Бык для разведения
5	1005	Корова	6	самка	Швицкая	Серый	Возрастные проблемы	2019-05-12	Старшая корова в стаде
6	1006	Корова	4	самка	Абердин-ангус	Черный	Здорова	2021-06-05	Мясная порода
8	1008	Корова	6	самка	Джерсейская	Коричневый	Проблемы с весом	2019-08-12	Требуется наблюдение
9	1009	Корова	4	самец	Швицкая	Серый	Здорова	2020-09-10	Используется для размножения
10	1010	Корова	5	самка	Голштинская	Черно-белый	Здорова	2019-10-15	Основная молочная корова
12	2002	Овца	4	самец	Меринос	Серый	Здорова	2021-02-05	Баран для размножения
13	2003	Овца	4	самка	Суффольк	Белый	Необходима диагностика	2021-03-15	Есть подозрения на инфекцию
15	2005	Овца	5	самец	Романовская	Черный	Возрастные изменения	2020-05-30	Пожилой баран, используется редко
16	2006	Овца	3	самка	Каракульская	Серый	Здорова	2022-06-15	Используется для разведения
17	2007	Овца	5	самка	Меринос	Белый	Здорова	2020-07-20	Шерстяная порода
18	2008	Овца	4	самец	Суффольк	Черный	Здорова	2021-08-10	Баран для размножения
20	2010	Овца	6	самец	Каракульская	Черный	Возрастные изменения	2019-10-01	Пожилой баран
21	3001	Лошадь	5	самка	Орловский рысак	Гнедой	Здорова	2020-01-10	Участвует в соревнованиях
22	3002	Лошадь	7	самец	Арабская	Серый	Возрастные проблемы с суставами	2018-02-20	Используется для размножения
23	3003	Лошадь	7	самка	Шайрская	Рыжий	Здорова	2018-03-30	Рабочая лошадь для фермы
24	3004	Лошадь	3	самка	Клейдесдаль	Черный	Здорова	2022-04-15	Молодая и активная
25	3005	Лошадь	8	самец	Орловский рысак	Гнедой	Старение	2017-05-10	Пожилая лошадь для отдыха
26	3006	Лошадь	8	самка	Арабская	Серый	Возрастные проблемы	2017-06-20	Старшая лошадь в стаде
27	3007	Лошадь	6	самец	Орловский рысак	Рыжий	Здорова	2019-07-25	Активный жеребец
28	3008	Лошадь	4	самка	Клейдесдаль	Черный	Здорова	2021-08-12	Используется на ферме
29	3009	Лошадь	9	самка	Шайрская	Рыжий	Требует диагностики	2016-09-15	Небольшие проблемы с ногами
30	3010	Лошадь	7	самец	Орловский рысак	Гнедой	Возрастные изменения	2018-10-05	Используется для отдыха
31	4001	Курица	1	самка	Леггорн	Белый	Здорова	2024-01-05	Молодая несушка
32	4002	Курица	3	самка	Плимутрок	Коричневый	Здорова	2022-02-10	Стабильная яйценоскость
33	4003	Курица	4	самец	Брама	Серый	Здорова	2021-03-15	Петух для размножения
35	4005	Курица	5	самец	Андалузская	Черный	Возрастные изменения	2020-05-25	Старший петух
36	4006	Курица	3	самка	Леггорн	Белый	Здорова	2022-06-10	Постоянная яйценоскость
38	4008	Курица	4	самец	Брама	Серый	Здорова	2021-08-20	Петух для разведения
39	4009	Курица	5	самка	Андалузская	Черный	Возрастные изменения	2020-09-10	Снижение яйценоскости
40	4010	Курица	1	самка	Леггорн	Белый	Здорова	2024-10-05	Совсем молодая
\.


--
-- Data for Name: clients; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.clients (id, company_name, type, contact_phone, email) FROM stdin;
1	ООО «АгроПром»	Поставщик	123-456-789	contact@agroprom.ru
2	ИП «СельхозСнаб»	Поставщик	987-654-321	info@selhozsnab.ru
3	ООО «Зеленая Линия»	Клиент	555-123-456	order@greenline.com
4	ООО «Фермерский уголок»	Клиент	777-222-111	support@farmcorner.com
5	ИП «Евгений Ветров»	Поставщик	555-555-555	contact@windfarms.ru
6	ООО «Овощи на даче»	Клиент	333-444-555	order@veggiesonfarm.com
7	ООО «Растениеводы»	Поставщик	666-888-777	info@plantgrowers.com
8	ИП «Дмитрий Агрофирма»	Клиент	111-999-555	info@agrofirm-dm.ru
9	ООО «Аграрные поставки»	Поставщик	888-222-333	contact@agrar-supply.com
10	ООО «Плодородная Земля»	Клиент	444-333-222	contact@fertileland.ru
11	ООО «Зеленая Линия»	\N	555-123-456	order@greenline.com
12	ИП «Евгений Ветров»	\N	555-555-555	contact@windfarms.ru
\.


--
-- Data for Name: clients_suppliers; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.clients_suppliers (id, company_name, type, contact_phone, email, services, products) FROM stdin;
5	ИП «Евгений Ветров»	Поставщик	555-555-555	contact@windfarms.ru	\N	\N
6	ООО «Овощи на даче»	Клиент	333-444-555	order@veggiesonfarm.com	\N	\N
7	ООО «Растениеводы»	Поставщик	666-888-777	info@plantgrowers.com	\N	\N
8	ИП «Дмитрий Агрофирма»	Клиент	111-999-555	info@agrofirm-dm.ru	\N	\N
9	ООО «Аграрные поставки»	Поставщик	888-222-333	contact@agrar-supply.com	\N	\N
10	ООО «Плодородная Земля»	Клиент	444-333-222	contact@fertileland.ru	\N	\N
11	ООО «АгроПром»	Поставщик	123-456-789	contact@agroprom.ru	\N	\N
12	ИП «СельхозСнаб»	Поставщик	987-654-321	info@selhozsnab.ru	\N	\N
13	ООО «Зеленая Линия»	Клиент	555-123-456	order@greenline.com	\N	\N
14	ООО «Фермерский уголок»	Клиент	777-222-111	support@farmcorner.com	\N	\N
15	ИП «Евгений Ветров»	Поставщик	555-555-555	contact@windfarms.ru	\N	\N
16	ООО «Овощи на даче»	Клиент	333-444-555	order@veggiesonfarm.com	\N	\N
17	ООО «Растениеводы»	Поставщик	666-888-777	info@plantgrowers.com	\N	\N
18	ИП «Дмитрий Агрофирма»	Клиент	111-999-555	info@agrofirm-dm.ru	\N	\N
19	ООО «Аграрные поставки»	Поставщик	888-222-333	contact@agrar-supply.com	\N	\N
20	ООО «Плодородная Земля»	Клиент	444-333-222	contact@fertileland.ru	\N	\N
2	ИП «СельхозСнаб»l	Поставщик	987-654-321	info@selhozsnab.ru	\N	\N
3	ООО «Зеленая Линия»d	Клиент	555-123-456	order@greenline.com	\N	\N
1	ООО «АгроПром»	Клиент	123-456-789	contact@agroprom.ru	\N	\N
21	ООО «Молочные продукты»	Клиент	555-666-777	milkclient@example.com	Покупка молочной продукции	\N
22	ИП «Александр Мясник»	Клиент	444-333-222	meatclient@example.com	Покупка мясной продукции	\N
23	ООО «Свежие овощи»	Клиент	888-999-000	vegclient@example.com	Покупка овощей и фруктов	\N
24	ИП «Анна Зерновая»	Клиент	777-888-999	grainclient@example.com	Покупка зерновых культур	\N
25	ООО «Молочный завод»	Поставщик	555-111-222	dairyfactory@example.com	\N	Молочная продукция
26	ИП «Фермерский дом»	Поставщик	333-444-555	farmhouse@example.com	\N	Мясная продукция
27	ООО «Овощной рай»	Поставщик	999-888-777	veggienirvana@example.com	\N	Овощи и фрукты
28	ИП «Зерновой мир»	Поставщик	666-555-444	grainworld@example.com	\N	Зерновые культуры
4	ООО «Фермерский уголок»	Клиент	777-222-112	support@farmcorner.com	\N	\N
\.


--
-- Data for Name: crops; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.crops (id, name, area, yield, planting_date, harvest_date, growth_stage, notes, seeds_or_fertilizers) FROM stdin;
2	Кукуруза	85.70	5.20	2025-04-01	2025-09-20	Рост	Требуется больше воды	\N
3	Рапс	40.30	1.80	2025-05-15	2025-10-10	Посадка	Рекомендуется удобрение	\N
5	Ячмень	100.20	4.10	2025-03-30	2025-08-20	Рост	Урожайность ниже ожидаемой	\N
6	Овес	90.80	3.50	2025-04-10	2025-09-15	Сбор	Проблемы с вредителями	\N
11	Лук	15.00	8.00	2025-03-20	2025-07-10	Сбор	Хороший урожай	\N
15	Свекла	45.00	9.00	2025-04-15	2025-09-15	Рост	Хороший рост при удобрении	\N
17	Яблоки	12.50	\N	2025-04-10	2025-09-10	Цветение	Ожидается высокий урожай	\N
18	Груши	10.00	\N	2025-04-15	2025-09-15	Цветение	Требуется опыление	\N
19	Вишня	8.00	\N	2025-04-01	2025-07-20	Созревание	Урожай ниже обычного	\N
20	Клубника	5.00	1.80	2025-03-25	2025-06-05	Сбор	Ягоды крупные и сочные	\N
10	Морковь	25.00	12.00	2025-04-25	2025-08-25	Рост	Требуется мульчирование	Пшеница
13	Капуста	18.00	10.50	2025-03-25	2025-06-20	Сбор	Нет значительных проблем	Капуста
14	Кукуруза сахарная	60.00	6.00	2025-04-05	2025-08-25	Сбор	Рекомендовано увеличение полива	Картофель
4	Соя	70.00	2.30	2024-04-20	2025-09-05	Сбор	Требуется дополнительный контроль сорняков	\N
7	Подсолнечникr	50.50	2.70	2024-05-01	2025-09-25	Сбор	Хорошие условия для роста	\N
8	Гречиха	30.00	1.20	2024-05-20	2025-09-10	Рост	Засуха в первые месяцы	\N
9	Картофель	200.00	15.00	2023-04-15	2025-08-30	Сбор	Качество клубней отличное	\N
16	Рис	150.00	5.50	2024-05-01	2025-10-01	Посадка	Требуется больше воды для орошения	\N
1	Кукуруза	120.55	3.80	2025-03-10	2025-08-15	Сбор	Высокая урожайность	\N
12	Томаты	10.00	20.00	2025-04-01	2025-07-30	Рост	Равномерное созревание	Томаты
\.


--
-- Data for Name: diagnosis_and_treatment; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.diagnosis_and_treatment (id, animal_id, diagnosis_date, diagnosis, treatment, notes) FROM stdin;
1	1001	2023-01-01	Проблемы с шерстью	Обработка специальным средством	Животное быстро выздоровело
2	1002	2023-02-01	Проблемы с желудком	Лечение антибиотиками	Животное в процессе выздоровления
3	1003	2023-03-01	Проблемы с ногами	Лечение противовоспалительными препаратами	Животное в процессе выздоровления
4	1007	\N	Кашель	Укол	Да
5	2009	\N	sdfsfd	dfsdfsd	dfsd
6	4004	\N	dssd	fdssffdsff	fsdfs
7	1006	\N	бб	бб	бб
8	1006	\N	sdasd	dsadasd	asdasd
9	1006	\N		dfsdfsd	
\.


--
-- Data for Name: examinations; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.examinations (id, animal_id, examination_date, result, notes) FROM stdin;
1	1001	2023-01-01	Здорова	Животное в хорошем состоянии
2	1002	2023-02-01	Здорова	Небольшие проблемы с шерстью
3	1003	2023-03-01	Здорова	Животное в отличном состоянии
4	1007	\N	ввыв	аыв
5	2009	\N	fdsfd	dsfsfd
6	1002	\N	fdsf	fsdfsdf
7	4004	\N	dfsdf	fsdfsd
8	1006	\N	авыа	ваы
9	1006	\N	dfsdfs	fsdfdsf
\.


--
-- Data for Name: finances; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.finances (id, date, income, expense) FROM stdin;
\.


--
-- Data for Name: growth_and_development; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.growth_and_development (id, crop_id, growth_stage, check_date, notes) FROM stdin;
1	1	Рост	2023-04-01	Культура растет нормально
2	1	Цветение	2023-05-01	Цветки начали распускаться
3	2	Рост	2023-04-05	Культура растет медленно
4	2	Цветение	2023-05-05	Цветки начали распускаться
5	3	Рост	2023-04-10	Культура растет быстро
6	3	Цветение	2023-05-10	Цветки полностью распустились
7	19	Рост нормальный	2025-02-16	норм
8	6	Лаг-фаза	2025-05-10	
\.


--
-- Data for Name: history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.history (id, clients_id, change_time, change_description) FROM stdin;
1	4	2024-12-20 15:31:09.949066	Имя: Курица → Курицаf
2	11	2024-12-20 16:20:33.209162	Имя: Курица → Курицаf
3	11	2024-12-20 16:20:41.363438	Имя: Курицаf → Курицаfa
\.


--
-- Data for Name: orderss; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.orderss (id, crop_id, order_date, quantity, customer_name, delivery_date, status, notes) FROM stdin;
2	2	2025-01-02	50.00	ООО Рога и Копыта	2025-01-15	Доставлен	Безналичная оплата.
3	3	2025-01-03	15.00	ООО Урожай	\N	Отменён	Клиент отменил заказ.
4	4	2025-01-05	20.00	ЗАО Зерно	2025-01-12	Ожидает	Доставка в ночное время.
5	5	2025-01-06	30.00	Фермер Иван	2025-01-18	Доставлен	Частичная предоплата.
6	1	2025-01-07	12.50	Компания Тест	\N	Ожидает	Требуется подтверждение доставки.
7	3	2025-01-08	40.00	ООО АгроПром	2025-01-20	Ожидает	Скидка 5% на крупный заказ.
8	2	2025-01-09	18.00	Фермерское хозяйство №2	2025-01-22	Доставлен	Доставка по адресу склада.
9	4	2025-01-10	22.00	ЗАО Колосок	\N	Ожидает	Клиент запросил расчётный счёт.
10	5	2025-01-11	8.00	ООО Урожай	2025-01-25	Доставлен	Поставлено без задержек.
11	1	2025-01-12	45.00	Компания Тест	\N	Отменён	Ошибка при заказе.
12	3	2025-01-13	60.00	ООО АгроМир	2025-01-30	Ожидает	Ожидается оплата.
13	4	2025-01-14	35.00	ООО Рога и Копыта	2025-02-01	Доставлен	Оплата получена полностью.
14	2	2025-01-15	25.00	ЗАО АгроПлан	2025-02-05	Ожидает	Специальные условия доставки.
15	5	2025-01-16	10.00	Фермерское хозяйство №3	2025-02-07	Ожидает	Доставка собственным транспортом.
1	1	2025-01-01	25.52	Фермерское хозяйство №1	2025-01-10	Ожидает	Срочная доставка.
17	2	2005-02-12	2.00	f	2004-03-12	Доставлен	\N
\.


--
-- Data for Name: seeds_and_fertilizers; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.seeds_and_fertilizers (id, name, type, quantity, delivery_date, notes) FROM stdin;
1	Пшеница	Семена	100.00	2023-01-01	Высокое качество
2	Азотное удобрение	Удобрения	50.00	2023-02-01	Для пшеницы
3	Ячмень	Семена	80.00	2023-03-01	Стандартное качество
4	Фосфорное удобрение	Удобрения	70.00	2023-04-01	Для ячменя
5	Пшеница	Семена	100.50	2023-01-01	Высокое качество
6	Ячмень	Семена	80.00	2023-02-01	Стандартное качество
7	Картофель	Семена	150.00	2023-03-01	Отличная урожайность
8	Овес	Семена	70.00	2023-04-01	Подходит для кормления
9	Рис	Семена	200.00	2023-05-01	Требует особого ухода
10	Кукуруза	Семена	300.00	2023-06-01	Высокая урожайность
11	Томаты	Семена	50.00	2023-07-01	Для теплиц
12	Морковь	Семена	70.00	2023-08-01	Быстрый рост
13	Свекла	Семена	60.00	2023-09-01	Хорошая урожайность
14	Капуста	Семена	120.00	2023-10-01	Для холодного сезона
15	Азотное удобрение	Удобрения	50.00	2023-01-01	Для пшеницы
16	Фосфорное удобрение	Удобрения	40.00	2023-02-01	Для ячменя
17	Калийное удобрение	Удобрения	60.00	2023-03-01	Для картофеля
18	Минеральное удобрение	Удобрения	70.00	2023-04-01	Для овса
19	Органическое удобрение	Удобрения	80.00	2023-05-01	Для риса
20	Комплексное удобрение	Удобрения	90.00	2023-06-01	Для кукурузы
21	Микроэлементы	Удобрения	30.00	2023-07-01	Для томатов
22	Гумус	Удобрения	50.00	2023-08-01	Для моркови
23	Компост	Удобрения	40.00	2023-09-01	Для свеклы
24	Нитрат аммония	Удобрения	60.00	2023-10-01	Для капусты
25	Овес	Семена	80.00	2023-02-01	Для кормления скота
26	Рис	Семена	200.00	2023-05-01	Требует много воды
27	Кукуруза	Семена	300.00	2023-06-01	Высокая урожайность
28	Томаты	Семена	50.00	2023-07-01	Для теплиц
29	Морковь	Семена	70.00	2023-08-01	Быстрый рост
30	Свекла	Семена	60.00	2023-09-01	Хорошая урожайность
31	Капуста	Семена	120.00	2023-10-01	Для холодного сезона
32	Лук	Семена	40.00	2023-11-01	Для зимнего хранения
33	Чеснок	Семена	30.00	2023-12-01	Для приготовления блюд
34	Перец	Семена	50.00	2024-01-01	Для теплиц
35	Азотное удобрение	Удобрения	50.00	2023-01-01	Для пшеницы
36	Фосфорное удобрение	Удобрения	40.00	2023-02-01	Для ячменя
37	Калийное удобрение	Удобрения	60.00	2023-03-01	Для картофеля
38	Минеральное удобрение	Удобрения	70.00	2023-04-01	Для овса
39	Органическое удобрение	Удобрения	80.00	2023-05-01	Для риса
40	Комплексное удобрение	Удобрения	90.00	2023-06-01	Для кукурузы
41	Микроэлементы	Удобрения	30.00	2023-07-01	Для томатов
42	Гумус	Удобрения	50.00	2023-08-01	Для моркови
43	Компост	Удобрения	40.00	2023-09-01	Для свеклы
44	Нитрат аммония	Удобрения	60.00	2023-10-01	Для капусты
45	Суперфосфат	Удобрения	50.00	2023-11-01	Для озимых культур
46	Калимагнезия	Удобрения	40.00	2023-12-01	Для подкормки
47	Аммиачная селитра	Удобрения	60.00	2024-01-01	Для ранневесеннего применения
\.


--
-- Data for Name: suppliers; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.suppliers (id, company_name, contact_name, contact_phone, email, address) FROM stdin;
1	ООО «АгроПром»	Иванов Иван	123-456-789	contact@agroprom.ru	ул. Сельхозная, 12, Москва
2	ИП «СельхозСнаб»	Петров Петр	987-654-321	info@selhozsnab.ru	ул. Фермерская, 34, Ростов-на-Дону
3	ИП «Евгений Ветров»	Евгений Ветров	555-555-555	contact@windfarms.ru	ул. Ветровская, 1, Санкт-Петербург
4	ООО «Растениеводы»	Сидоров Сидор	666-888-777	info@plantgrowers.com	ул. Агро, 23, Казань
5	ООО «Аграрные поставки»	Петров Петр	888-222-333	contact@agrar-supply.com	ул. Поставщиков, 45, Нижний Новгород
\.


--
-- Data for Name: userr; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.userr (id, username, password_hash, role) FROM stdin;
1	Ivan	a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3	admin
2	Alex	a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3	accountant
3	Misha	a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3	vetdoctor
4	Olya	a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3	agronomist
\.


--
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.users (id, username, password, role) FROM stdin;
2	Alex	Alex123	accountant
1	Ivan	Ivan123	admin
3	Misha	123	vetdoctor
4	Olya	123	agronomist
\.


--
-- Data for Name: workers; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.workers (id, name, "position", age, salary, taskdescription, taskdate, workamount) FROM stdin;
3	Иван Иванов	Агроном	35	50000.00	Удобрение почвы	2024-12-03	17
8	Анна Смирнова	Бухгалтер	30	45000.00	Составление отчета	2024-12-02	1
9	Петр Петров	Механик	40	55000.00	Ремонт трактора	2024-12-03	2
10	Екатерина Сидорова	Зоотехник	28	47000.00	Уход за животными	2024-12-04	5
11	Алексей Кузнецов	Тракторист	45	52000.00	Пахота поля	2024-12-05	8
12	Мария Федорова	Ветеринар	32	48000.00	Осмотр животных	2024-12-06	3
13	Дмитрий Орлов	Скотовод	38	49000.00	Уход за скотом	2024-12-07	6
14	Ольга Зайцева	Агроном	29	46000.00	Удобрение почвы	2024-12-08	4
15	Сергей Ковалев	Складской рабочий	33	43000.00	Прием товара	2024-12-09	7
16	Наталья Беляева	Секретарь	27	40000.00	Документооборот	2024-12-10	1
2	Анна Смирнов	Бухгалтер	31	45000.00	Составление отчета	2024-12-02	1
\.


--
-- Data for Name: workerstasks; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.workerstasks (id, name, "position", age, salary, taskdescription, taskdate, workamount) FROM stdin;
1	Иван Иванов	Агроном	35	50000.00	Посадка урожая	2024-12-01	10
2	Анна Смирнова	Бухгалтер	30	45000.00	Составление отчета	2024-12-02	1
3	Иван Иванов	Агроном	35	50000.00	Удобрение почвы	2024-12-03	15
\.


--
-- Name: animals_chip_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.animals_chip_id_seq', 1, true);


--
-- Name: animals_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.animals_id_seq', 42, true);


--
-- Name: clients_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.clients_id_seq', 12, true);


--
-- Name: clients_suppliers_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.clients_suppliers_id_seq', 28, true);


--
-- Name: crops_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.crops_id_seq', 20, true);


--
-- Name: diagnosis_and_treatment_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.diagnosis_and_treatment_id_seq', 9, true);


--
-- Name: examinations_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.examinations_id_seq', 9, true);


--
-- Name: finances_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.finances_id_seq', 1, false);


--
-- Name: growth_and_development_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.growth_and_development_id_seq', 8, true);


--
-- Name: history_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.history_id_seq', 3, true);


--
-- Name: orderss_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.orderss_id_seq', 17, true);


--
-- Name: seeds_and_fertilizers_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.seeds_and_fertilizers_id_seq', 47, true);


--
-- Name: suppliers_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.suppliers_id_seq', 5, true);


--
-- Name: userr_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.userr_id_seq', 4, true);


--
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.users_id_seq', 4, true);


--
-- Name: workers_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.workers_id_seq', 16, true);


--
-- Name: workerstasks_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.workerstasks_id_seq', 3, true);


--
-- Name: animals animals_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.animals
    ADD CONSTRAINT animals_pkey PRIMARY KEY (id);


--
-- Name: clients clients_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.clients
    ADD CONSTRAINT clients_pkey PRIMARY KEY (id);


--
-- Name: clients_suppliers clients_suppliers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.clients_suppliers
    ADD CONSTRAINT clients_suppliers_pkey PRIMARY KEY (id);


--
-- Name: crops crops_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.crops
    ADD CONSTRAINT crops_pkey PRIMARY KEY (id);


--
-- Name: diagnosis_and_treatment diagnosis_and_treatment_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.diagnosis_and_treatment
    ADD CONSTRAINT diagnosis_and_treatment_pkey PRIMARY KEY (id);


--
-- Name: examinations examinations_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.examinations
    ADD CONSTRAINT examinations_pkey PRIMARY KEY (id);


--
-- Name: finances finances_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.finances
    ADD CONSTRAINT finances_pkey PRIMARY KEY (id);


--
-- Name: growth_and_development growth_and_development_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.growth_and_development
    ADD CONSTRAINT growth_and_development_pkey PRIMARY KEY (id);


--
-- Name: history history_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.history
    ADD CONSTRAINT history_pkey PRIMARY KEY (id);


--
-- Name: orderss orderss_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.orderss
    ADD CONSTRAINT orderss_pkey PRIMARY KEY (id);


--
-- Name: seeds_and_fertilizers seeds_and_fertilizers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.seeds_and_fertilizers
    ADD CONSTRAINT seeds_and_fertilizers_pkey PRIMARY KEY (id);


--
-- Name: suppliers suppliers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.suppliers
    ADD CONSTRAINT suppliers_pkey PRIMARY KEY (id);


--
-- Name: animals unique_chip_id; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.animals
    ADD CONSTRAINT unique_chip_id UNIQUE (chip_id);


--
-- Name: userr userr_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.userr
    ADD CONSTRAINT userr_pkey PRIMARY KEY (id);


--
-- Name: userr userr_username_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.userr
    ADD CONSTRAINT userr_username_key UNIQUE (username);


--
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id);


--
-- Name: users users_username_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_username_key UNIQUE (username);


--
-- Name: workers workers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.workers
    ADD CONSTRAINT workers_pkey PRIMARY KEY (id);


--
-- Name: workerstasks workerstasks_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.workerstasks
    ADD CONSTRAINT workerstasks_pkey PRIMARY KEY (id);


--
-- Name: clients clients_changes; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER clients_changes AFTER INSERT OR DELETE OR UPDATE ON public.clients FOR EACH ROW EXECUTE FUNCTION public.log_changes();


--
-- Name: diagnosis_and_treatment diagnosis_and_treatment_animal_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.diagnosis_and_treatment
    ADD CONSTRAINT diagnosis_and_treatment_animal_id_fkey FOREIGN KEY (animal_id) REFERENCES public.animals(chip_id);


--
-- Name: examinations examinations_animal_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.examinations
    ADD CONSTRAINT examinations_animal_id_fkey FOREIGN KEY (animal_id) REFERENCES public.animals(chip_id);


--
-- Name: growth_and_development growth_and_development_crop_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.growth_and_development
    ADD CONSTRAINT growth_and_development_crop_id_fkey FOREIGN KEY (crop_id) REFERENCES public.crops(id);


--
-- Name: history history_clients_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.history
    ADD CONSTRAINT history_clients_id_fkey FOREIGN KEY (clients_id) REFERENCES public.clients(id);


--
-- Name: orderss orderss_crop_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.orderss
    ADD CONSTRAINT orderss_crop_id_fkey FOREIGN KEY (crop_id) REFERENCES public.crops(id) ON DELETE CASCADE;


--
-- PostgreSQL database dump complete
--

