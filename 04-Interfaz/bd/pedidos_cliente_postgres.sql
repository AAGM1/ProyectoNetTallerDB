--
-- PostgreSQL database dump
--

\restrict 0WjiBjKrbZxcdoQj8FLv9bbDXuobQLuLTDigd2x6ekkapzVfsRMApUdznCdwHJE

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: fn_actualizaciones(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_actualizaciones() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE productos
    SET existencias = existencias - NEW.unidades
    WHERE idProducto = NEW.idProducto;

    UPDATE clientes
    SET puntosTotales = puntosTotales +
        CASE
            WHEN NEW.costoTotal > 1500 THEN 15
            WHEN NEW.costoTotal >= 800 THEN 10
            ELSE 5
        END
    WHERE idCliente = NEW.idCliente;

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.fn_actualizaciones() OWNER TO postgres;

--
-- Name: fn_calcular_costo(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_calcular_costo() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    precio NUMERIC(10,2);
BEGIN
    SELECT costo INTO precio FROM productos WHERE idProducto = NEW.idProducto;
    NEW.costoTotal := precio * NEW.unidades;
    RETURN NEW;
END;
$$;


ALTER FUNCTION public.fn_calcular_costo() OWNER TO postgres;

--
-- Name: fn_descuento_puntos(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_descuento_puntos() RETURNS trigger
    LANGUAGE plpgsql
    AS $_$
DECLARE
    v_puntos    INTEGER;
    v_descuento INTEGER;
BEGIN
    SELECT puntostotales INTO v_puntos
    FROM clientes
    WHERE idcliente = NEW.idcliente
    FOR UPDATE;

    -- CADA 10 PUNTOS = $1, SIN PASARSE DEL TOTAL
    v_descuento := LEAST(v_puntos / 10, FLOOR(NEW.costototal)::INTEGER);

    IF v_descuento > 0 THEN
        NEW.costototal := NEW.costototal - v_descuento;

        UPDATE clientes
        SET puntostotales = puntostotales - (v_descuento * 10)
        WHERE idcliente = NEW.idcliente;
    END IF;

    RETURN NEW;
END;
$_$;


ALTER FUNCTION public.fn_descuento_puntos() OWNER TO postgres;

--
-- Name: fn_devolucion(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_devolucion() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    puntos INTEGER;
BEGIN
    -- REGRESAR EL STOCK
    UPDATE productos
    SET existencias = existencias + OLD.unidades
    WHERE idProducto = OLD.idProducto;

    -- QUITAR LOS PUNTOS QUE DIO ESA VENTA
    puntos := CASE
        WHEN OLD.costoTotal > 1500 THEN 15
        WHEN OLD.costoTotal >= 800 THEN 10
        ELSE 5
    END;

    UPDATE clientes
    SET puntosTotales = GREATEST(puntosTotales - puntos, 0)
    WHERE idCliente = OLD.idCliente;

    RETURN OLD;
END;
$$;


ALTER FUNCTION public.fn_devolucion() OWNER TO postgres;

--
-- Name: fn_listar_pedidos(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_listar_pedidos() RETURNS TABLE(folio integer, cliente character varying, producto character varying, unidades integer, total numeric)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT p.idpedido, c.nombre, pr.nombre, p.unidades, p.costototal
    FROM pedidos p
    JOIN clientes c ON c.idcliente = p.idcliente
    JOIN productos pr ON pr.idproducto = p.idproducto
    ORDER BY p.idpedido DESC;
END;
$$;


ALTER FUNCTION public.fn_listar_pedidos() OWNER TO postgres;

--
-- Name: sp_devolver_pedido(integer); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.sp_devolver_pedido(IN p_idpedido integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pedidos WHERE idpedido = p_idpedido) THEN
        RAISE EXCEPTION 'EL PEDIDO % NO EXISTE', p_idpedido;
    END IF;

    DELETE FROM pedidos WHERE idpedido = p_idpedido;
END;
$$;


ALTER PROCEDURE public.sp_devolver_pedido(IN p_idpedido integer) OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: clientes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.clientes (
    idcliente integer NOT NULL,
    nombre character varying(100) NOT NULL,
    telefono character varying(20),
    puntostotales integer DEFAULT 0,
    CONSTRAINT chk_clientes_nombre CHECK ((TRIM(BOTH FROM nombre) <> ''::text)),
    CONSTRAINT chk_clientes_nombre_sinnumeros CHECK (((nombre)::text ~ '^[A-Za-z ]+$'::text)),
    CONSTRAINT chk_clientes_telefono CHECK (((telefono)::text ~ '^[0-9]{10}$'::text))
);


ALTER TABLE public.clientes OWNER TO postgres;

--
-- Name: clientes_idcliente_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.clientes ALTER COLUMN idcliente ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.clientes_idcliente_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: pedidos; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.pedidos (
    idpedido integer NOT NULL,
    idcliente integer,
    idproducto integer,
    unidades integer NOT NULL,
    fecha timestamp without time zone DEFAULT now(),
    costototal numeric(10,2)
);


ALTER TABLE public.pedidos OWNER TO postgres;

--
-- Name: pedidos_idpedido_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.pedidos ALTER COLUMN idpedido ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.pedidos_idpedido_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: productos; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.productos (
    idproducto integer NOT NULL,
    nombre character varying(100) NOT NULL,
    costo numeric(10,2) NOT NULL,
    existencias integer DEFAULT 0,
    CONSTRAINT chk_productos_nombre CHECK ((TRIM(BOTH FROM nombre) <> ''::text))
);


ALTER TABLE public.productos OWNER TO postgres;

--
-- Name: productos_idproducto_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.productos ALTER COLUMN idproducto ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.productos_idproducto_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Data for Name: clientes; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.clientes (idcliente, nombre, telefono, puntostotales) FROM stdin;
1	AXEL GUZMAN	7331697956	0
2	JOVANNY RAMIREZ	7341423605	0
3	ANNALI TORRES	7341256359	0
4	MARIO GOMEZ	7341122323	0
5	JOSUE MORENO	7341234567	0
\.


--
-- Data for Name: pedidos; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.pedidos (idpedido, idcliente, idproducto, unidades, fecha, costototal) FROM stdin;
\.


--
-- Data for Name: productos; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.productos (idproducto, nombre, costo, existencias) FROM stdin;
1	PUENTE H L298N	90.00	50
2	TELEVISION	2500.00	70
3	RASURADORA	650.00	44
4	ROBOT TESLA	4000.00	18
5	LECHE ENTERA	26.50	90
6	AUDIFONOS	850.00	30
\.


--
-- Name: clientes_idcliente_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.clientes_idcliente_seq', 5, true);


--
-- Name: pedidos_idpedido_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.pedidos_idpedido_seq', 1, false);


--
-- Name: productos_idproducto_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.productos_idproducto_seq', 6, true);


--
-- Name: clientes clientes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.clientes
    ADD CONSTRAINT clientes_pkey PRIMARY KEY (idcliente);


--
-- Name: pedidos pedidos_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pedidos
    ADD CONSTRAINT pedidos_pkey PRIMARY KEY (idpedido);


--
-- Name: productos productos_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.productos
    ADD CONSTRAINT productos_pkey PRIMARY KEY (idproducto);


--
-- Name: pedidos trg_actualizaciones; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_actualizaciones AFTER INSERT ON public.pedidos FOR EACH ROW EXECUTE FUNCTION public.fn_actualizaciones();


--
-- Name: pedidos trg_calcular_costo; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_calcular_costo BEFORE INSERT ON public.pedidos FOR EACH ROW EXECUTE FUNCTION public.fn_calcular_costo();


--
-- Name: pedidos trg_descuento_puntos; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_descuento_puntos BEFORE INSERT ON public.pedidos FOR EACH ROW EXECUTE FUNCTION public.fn_descuento_puntos();


--
-- Name: pedidos trg_devolucion; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_devolucion AFTER DELETE ON public.pedidos FOR EACH ROW EXECUTE FUNCTION public.fn_devolucion();


--
-- Name: pedidos pedidos_idcliente_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pedidos
    ADD CONSTRAINT pedidos_idcliente_fkey FOREIGN KEY (idcliente) REFERENCES public.clientes(idcliente) ON DELETE CASCADE;


--
-- Name: pedidos pedidos_idproducto_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pedidos
    ADD CONSTRAINT pedidos_idproducto_fkey FOREIGN KEY (idproducto) REFERENCES public.productos(idproducto) ON DELETE CASCADE;


--
-- PostgreSQL database dump complete
--

\unrestrict 0WjiBjKrbZxcdoQj8FLv9bbDXuobQLuLTDigd2x6ekkapzVfsRMApUdznCdwHJE

